# LTMCB_W4Share
# W4Share

**Quota-aware group file sharing for Windows PCs on a shared Wi-Fi network (such as a mobile hotspot).**

> **Stack:** C# · .NET 8 (WinForms) · TCP Sockets · SharpPcap 6.3.0 / Npcap · SQLite  
> **Domains:** Network Programming · Packet Capture (BPF) · Custom Application Protocol · Windows Desktop

---

## Why W4Share?

When multiple PCs share a data-capped Wi-Fi hotspot, uncontrolled peer transfers can drain the allowance fast. W4Share solves this by letting one PC act as a **Coordinator (Server)** that approves group members and transfers, measures actual on-wire traffic via packet capture, and enforces a configurable data quota.

## Architecture

Control messages go through the **Server**; file payloads stream **peer-to-peer** directly over TCP.

```text
  [Station / Sender] ──(1. Request & Cost Check)──► [Server / Coordinator :65500+]
          │                                                    │
          │◄───────────────(2. Approve / Deny)─────────────────┤
          │                                                    │
          │                                        (3. Invite Receivers)
          │                                                    ▼
          └──(4. Direct ZIP Stream + Progress Acks :59001+)──► [Receivers :65001+]
          │
          └──(5. Report Captured Outbound Bytes)──► [Server updates quota]
```

* **Server (`65500+`):** Sets the group data quota (MB), admits members, serializes transfers (one active group transfer at a time), and approves or denies send requests.
* **Station (`65001+`):** Joins a Server via IPv4 and port, syncs group membership, and receives transfer invitations.
* **Sender (`59001+`):** Zips selected files/folders (190 MB / 16 s limit), requests approval, streams one TCP connection per accepting receiver, and reports actual outbound bytes on completion.
* **Receiver:** Accepts or declines invitations, streams the ZIP with a 130 KB buffer, sends back cumulative byte counts for live progress bars, verifies integrity, and auto-extracts into Explorer.

## Engineering Highlights

* **Live Packet-Level Metering (`SharpPcap` / `Npcap`):** Captures Wi-Fi traffic in promiscuous mode with BPF filters (`ip src <host> and ip dst <peer>` during probing; `ip src <host>` during transfers) to count real on-wire bytes rather than relying only on file sizes.
* **Overhead Calibration & Quota Guard:** Sends a ~1 MB probe over a 2.1 s capture window (refreshed every 15 min) to measure protocol overhead (`captured bytes / payload bytes`), automatically blocking transfers projected to use >= 95% of the remaining quota.
* **Custom Async TCP Protocol:** Uses opcode-prefixed, `:::`-delimited, null-terminated UTF-8 messages with `System.Text.Json` payloads and automatic fallback to the next free port.
* **Fault Handling & Local Persistence:** Resets state cleanly on Wi-Fi drop or unreachable server, probes peers after mid-transfer socket errors to separate user cancellations from dropped hosts, and stores device identity, peers, and transfer history in SQLite (`w4share.db`).

## Core Modules

| File | Role |
| --- | --- |
| `W4ShareServer.cs` | Coordinator listener, member admission, send approval, cost-rate probe, quota enforcement |
| `W4ShareStation.cs` | Member listener and local group membership state |
| `W4ShareSender.cs` | Compression, permission workflow, one-to-many TCP streaming, outbound byte reporting |
| `W4ShareReceiver.cs` | Direct TCP receive loop, byte-count progress acks, size verification, auto-unzip |
| `TrafficTracker.cs` | Active NIC resolution, promiscuous-mode SharpPcap capture, BPF filtering, byte counting |
| `Helper.cs` | Custom TCP message framing, port fallback, Wi-Fi IPv4 lookup, error recovery |
| `DatabaseAccessor.cs` | SQLite CRUD for `thisdevice`, `partner`, and `history` tables |

## Quick Start (Windows)

**Prerequisites:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and [Npcap](https://npcap.com/#download) (with privileges for promiscuous capture).

```powershell
dotnet build .\W4Share\W4Share.sln --configuration Release
Set-Location .\W4Share\bin\Release\net8.0-windows
.\W4Share.exe
```

Run `W4Share.exe` from the output directory so `w4share.db` resolves properly. Launch on 2+ PCs on the same Wi-Fi network, promote one machine to **Server**, and join from the others using its IPv4 address and port.

## Known Limitations

* **VM / Wired Testing:** Defaults to `NetworkInterfaceType.Wireless80211`. For Ethernet or VMs, switch to `NetworkInterfaceType.Ethernet` in `W4ShareServer.MeasureCostRate()`, `W4ShareSender.SendFile()`, and `Helper.GetWifiIPv4Address()`.
* **Capture Caveats:** SharpPcap can undercount traffic inside VMs, and the sender's `ip src <host>` filter may include concurrent outbound IPv4 traffic from the same host during a transfer.
