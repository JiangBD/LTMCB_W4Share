using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharpPcap;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Net;
using System.Security.Cryptography.Xml;
namespace W4Share
{
    internal class TrafficTracker
    {
        private static TrafficTracker Tracker = new TrafficTracker();
        private bool isCapturing {  get; set; }
        private ILiveDevice? currentDevice;
        private NetworkInterface? networkInterface;
        private static readonly object totalOutboundLock = new();
        private int totalOutbound;
        private static void ResetTracker() { Tracker.currentDevice = null; Tracker.networkInterface = null; Tracker.totalOutbound = 0;   }
        public static bool IsCapturing { get { return Tracker.isCapturing; } }
        public static void StartCapture(NetworkInterfaceType networkInterfaceType, string srcIp, string? dstIp)
        {   NetworkInterface nic = GetNIC(networkInterfaceType);
            ILiveDevice? device = null;
            foreach (var d in CaptureDeviceList.Instance)
                if (d.Description.Contains(nic.Description.ToLower(), StringComparison.OrdinalIgnoreCase)) { device = d; break; }
            ResetTracker();
            
            Tracker.currentDevice = device; Tracker.networkInterface = nic; Tracker.isCapturing = true;
            Console.WriteLine($"currentDevice: {device.Description}, Type: {networkInterfaceType.ToString()}");
            string srcAnddst = $"ip src {srcIp} and ip dst {dstIp}";
            string srcOnly = $"ip src {srcIp}";
            if ( networkInterfaceType == NetworkInterfaceType.Ethernet )
            {/// ETHERNET
                device.Open(DeviceModes.Promiscuous, 1000);
                
                device.Filter = !string.IsNullOrEmpty(dstIp) ? srcAnddst : srcOnly;
                
                device.OnPacketArrival += new PacketArrivalEventHandler(EthernetPacketArrivalHandlerMethod);
                // Start capturing packets
                device.StartCapture();// ----> MOST IMPORTANT!!!!
            }
            else
            {//Wireless80211
                device.Open(DeviceModes.Promiscuous, 1000);
                
                device.Filter = !string.IsNullOrEmpty(dstIp) ? srcAnddst : srcOnly;

                device.OnPacketArrival += new PacketArrivalEventHandler(Wireless80211PacketArrivalHandlerMethod);
                // Start capturing packets
                device.StartCapture();

            }
        }
        private static void Wireless80211PacketArrivalHandlerMethod(object sender, PacketCapture e)
        {
            RawCapture rawPacket = e.GetPacket();
            
            Task.Run(() => { lock (totalOutboundLock) { Tracker.totalOutbound += rawPacket.PacketLength; } });

        } 
        private static void EthernetPacketArrivalHandlerMethod(object sender, PacketCapture e)
        {    } // DO NOTHING, USE device.Statistics.ReceivedPackets INSTEAD!!
        public static int StopCapture()
        {
            Tracker.currentDevice.StopCapture(); Tracker.isCapturing = false;
            int x = -1;
            var type = Tracker.networkInterface.NetworkInterfaceType;
            Console.WriteLine(Tracker.currentDevice.Statistics.ToString());
            if (type == NetworkInterfaceType.Ethernet )
            {
                x = (int) Tracker.currentDevice.Statistics.ReceivedPackets * 1514;
            }
            else x = Tracker.totalOutbound; // Wireless80211                       
            return x;            
        }

        private static NetworkInterface GetNIC(NetworkInterfaceType interfaceType)
        {
            // Get all network interfaces
            NetworkInterface[] networkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
            // Find the wireless network interface
            NetworkInterface? searchedInterface = networkInterfaces
                .FirstOrDefault(ni => ni.NetworkInterfaceType == interfaceType
                && ni.OperationalStatus == OperationalStatus.Up);

            return searchedInterface;
        }

    }
}
