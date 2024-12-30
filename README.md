# LTMCB_W4Share
- Vì project sử dụng thư viện bắt gói tin trên hệ điều hành Windows, nên cần cài đặt npcap trước khi chạy. Có thể tải xuống npcap tại trang web chính thức của Nmap: https://nmap.org/
- Nếu chạy thử nghiệm project trên máy ảo thì cần lưu ý chuyển đổi giữa NetworkInterfaceType.Ethernet và NetworkInterfaceType.Wireless80211 cho phù hợp, cụ thể thì:
        -W4ShareServer.MeasureCostRate() gọi TrafficTracker.StartCapture() để ước lượng tình trạng băng thông
        -W4ShareSender.SendFile() cũng gọi TrafficTracker.StartCapture()
        -Helper.GetWifiIPv4Address() có dùng NetworkInterfaceType.Wireless80211 để lấy ra WiFi NIC
- Thư viện SharpPCap vẫn chưa hoạt động hiệu quả lắm trên máy ảo, do đó con số bắt được có thể sẽ thấp hơn thực tế 
