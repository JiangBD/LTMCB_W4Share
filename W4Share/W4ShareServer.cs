using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace W4Share
{
    internal class W4ShareServer
    {
        private W4ShareServer() {  }
        public Dictionary<string, W4ShareMemberInfo> PendingMembers;
        public Dictionary<string, W4ShareMemberInfo> CurrentMembers;
        public Dictionary<string, FileShareInfo> ReceiveInfos;
        public TcpListener TCPListener {  get; set; }
        private static readonly object subnetAvailableLock = new object(); // Lock object for synchronization
        private bool _isSubnetAvailable;
        public bool IsSubnetAvailable
        {get {    lock (subnetAvailableLock)       {   return _isSubnetAvailable;    }      }
        set  {    lock (subnetAvailableLock)       {      _isSubnetAvailable = value;   }     }    }
     //   public bool IsWifiDisrupted { get; set; }
        private static W4ShareServer? server;
        private static readonly object serverLock = new object();
        public static W4ShareServer? Server { get { lock (serverLock) { return server; } } private set { lock (serverLock) { server = value; } } }
       // public IUpdatable CurrentServerIUpdatable { get; set; }
        public int DataUsageQuota { get; set; }
        public int DataUsageUntilNow { get; set; }
        public CostRateStatistics Statistics { get; set; }

        public static void StopServer()
        {
            Server.PendingMembers.Clear();
            Server.CurrentMembers.Clear();
            Server.ReceiveInfos.Clear();
            Server.IsSubnetAvailable = false;
            if (Server.TCPListener != null) Server.TCPListener.Dispose();
            Server.TCPListener = null;
            Server = null;
        }

        public static void Start()
        {
            if (Server == null)
            { Server = new();
                Server.PendingMembers = new();
                Server.CurrentMembers = new();
                Server.ReceiveInfos = new();
                AddNewSubnetMember(W4ShareStation.Station.ThisDevice);
                // of course, 1st Member
                Server.IsSubnetAvailable = true;
                W4ShareStation.Station.IsServer = true;
                Server.DataUsageQuota = 0; Server.DataUsageUntilNow = 0;
                Server.Statistics = new CostRateStatistics() { CostRate = 0, LastMeasuredTime = DateTime.Now };
            } 

            Task.Run( async () =>
            {
                try
                {
                    string serverIP = Helper.GetWifiIPv4Address();
                    int serverPort = 65500;
                    TcpListener listener = Helper.GetTcpListener(serverPort, serverIP);
                    Server.TCPListener = listener;
                    SetThisStationServerInfo(listener);
                    

                    while (true)
                    {
                        // Waiting for members...
                        TcpClient member = await listener.AcceptTcpClientAsync();
                        IPEndPoint endpoint = (IPEndPoint)member.Client.RemoteEndPoint;
                        
                        // Handle client connection asynchronously
                        _ = HandleMember(member);
                    }
                }
                catch (Exception e)
                {
                    if (e.GetType() != typeof(SocketException)) Console.WriteLine($"Error: {e.Message}");
                }
            });
        }
        private static void SetThisStationServerInfo(TcpListener listener)
        {
            IPEndPoint endpoint = (IPEndPoint)listener.Server.LocalEndPoint;
            string IPAddr = endpoint.Address.ToString();
            int port = endpoint.Port;
            W4ShareStation.Station.ServerInfo.MemberID = W4ShareStation.Station.ThisDevice.MemberID;
            W4ShareStation.Station.ServerInfo.FullName = W4ShareStation.Station.ThisDevice.FullName;
            W4ShareStation.Station.ServerInfo.Details = W4ShareStation.Station.ThisDevice.Details;
            W4ShareStation.Station.ServerInfo.IPAddress = IPAddr;
            W4ShareStation.Station.ServerInfo.ListenPort = port;
        }
        private static async Task HandleMember(TcpClient member)
        {   
            NetworkStream stream = member.GetStream();
            try
            {
                // Start sending and receiving in parallel
                string message = await Helper.ReceiveMessageAsync(stream);

                HandleMessage(message, member);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Client error: {e.Message} , {e.StackTrace}");
            }
        }
        private static void HandleMessage(string message, TcpClient member)
        {
            try
            {
                
                    
                    if (message[0] == '1') { HandleJoinRequest(message); }
                    if (message[0] == '2') { HandleAvailabilityProbe(member); }
                    if (message[0] == '4') { HandleMemberExit(message); }
                    if (message[0] == '5') { HandleSendRequest(message); }
                    if (message[0] == 'F') { HandleFileSendReport(message); }
            }
            catch (SocketException soex) { }
            catch (Exception e)
            { if (e.GetType() != typeof(SocketException)) { Console.WriteLine(e.Message + " " + e.StackTrace.ToString());  }   }
            finally { member.Close(); }
            
        }
        
        private static void HandleJoinRequest(string message)
        {//1:::jsonStr<MemberInfo>
            string[] fields = message.Split(":::");
            W4ShareMemberInfo? memberInfo = JsonSerializer.Deserialize<W4ShareMemberInfo>(fields[1]);
            Server.PendingMembers.Add(memberInfo.IPAddress, memberInfo);
            ContentAreaTracker.ServerContentArea.UpdateDisplay("newpendingmember");
        }
        private static readonly object addNewSubnetMemberLock = new object();
        public static void AddNewSubnetMember(W4ShareMemberInfo memberInfo)
        {
            lock( addNewSubnetMemberLock )
            {
                string jsonCurrentMembers = JsonSerializer.Serialize(Server.CurrentMembers);
                string acceptanceMessage = "1:::1:::" + jsonCurrentMembers + "\0";
                Helper.SendMessageNoReply
                    (memberInfo.IPAddress, memberInfo.ListenPort, acceptanceMessage); // Send the list of existing members to the newcomer

                string jsonNewMember = JsonSerializer.Serialize(memberInfo);
                string broadcastMessage = "3:::" + jsonNewMember + "\0";
                foreach (KeyValuePair<string, W4ShareMemberInfo> kvp in Server.CurrentMembers)
                Helper.SendMessageNoReply(kvp.Value.IPAddress, kvp.Value.ListenPort, broadcastMessage); //Alert existing Members       
                
                Server.CurrentMembers.Add(memberInfo.IPAddress, memberInfo);// add the newcomer

            }        
        }
        private static void HandleAvailabilityProbe(TcpClient member)
        {
            var stream  = member.GetStream();
            string reply = (Server.IsSubnetAvailable) ? "1\0" : "0\0";
            byte[] bytes = Encoding.UTF8.GetBytes(reply);
            stream.WriteAsync(bytes, 0, bytes.Length);  
        }
        private static void HandleMemberExit(string memberMessage)
        {// 4:::IPAddr
            string[] fields = memberMessage.Split(":::");
            string IPAddr = fields[1];
            Server.CurrentMembers.Remove(IPAddr);
            string broadcastMessage = $"4:::{IPAddr}\0";
            try
            {
                foreach (var member in Server.CurrentMembers.Values)
                    Helper.SendMessageNoReply(member.IPAddress, member.ListenPort, broadcastMessage);
            }
            catch (Exception ex) { Console.WriteLine("Error while server is broadcasting member exit... " + ex.GetType().ToString()); }
        }
        private static void HandleSendRequest(string memberMessage)
        {//5:::jsonFileShareInfo
            string[] fields = memberMessage.Split(":::");
            FileShareInfo receiveInfo = JsonSerializer.Deserialize<FileShareInfo>(fields[1]);

            TimeSpan difference = DateTime.Now - Server.Statistics.LastMeasuredTime;
            double minute = difference.TotalMinutes;
            if (minute > 15 || Server.Statistics.CostRate <= 1)  MeasureCostRate();

            Console.WriteLine($"CostRate = {Server.Statistics.CostRate}, Measured at {Server.Statistics.LastMeasuredTime.ToString()}");           
            
            
            int quota = Server.DataUsageQuota; int usedData = Server.DataUsageUntilNow;
            int remainder = quota - usedData;
            if (0.95 * remainder <= Server.Statistics.CostRate * receiveInfo.TotalSize * receiveInfo.ReceiverAddresses.Length)
            {//                          1.05                   78540000 bytes                      3 receivers 
                string reply = "5:::0\0";
                Helper.SendMessageNoReply(receiveInfo.IPAddress, Server.CurrentMembers[receiveInfo.IPAddress].ListenPort, reply);
            }
            else
            {
                if (!Server.ReceiveInfos.ContainsKey(receiveInfo.IPAddress))
                { Server.ReceiveInfos.Add(receiveInfo.IPAddress, receiveInfo); Console.WriteLine("Received new send request!"); }               
            }
        }
        public static void MeasureCostRate()
        {
            
            /*if (Server.Statistics.CostRate <= 0 *//*|| minute > 15*//*)
            {*/
                if (Server.CurrentMembers.Count > 1)
                {
                    string anyReceiverIPAddress =
                        Server.CurrentMembers.FirstOrDefault(kvp => !kvp.Key.Equals(W4ShareStation.Station.ThisDevice.IPAddress)).Key;
                    int receiverPort = Server.CurrentMembers[anyReceiverIPAddress].ListenPort;

                    StringBuilder sb = new StringBuilder();
                    sb.Append('@'); for (int i = 1; i <= 999999; i++) sb.Append('1'); sb.Append('\0');
                    string probeMessage = sb.ToString();
                  TrafficTracker.StartCapture(NetworkInterfaceType.Wireless80211, W4ShareStation.Station.ThisDevice.IPAddress, anyReceiverIPAddress);
                    //TrafficTracker.StartCapture(NetworkInterfaceType.Ethernet, W4ShareStation.Station.ThisDevice.IPAddress, anyReceiverIPAddress);
                   
                    Helper.SendMessageNoReply(anyReceiverIPAddress, receiverPort, probeMessage);
                    Thread.Sleep(2100);
                    int totalOutbound = TrafficTracker.StopCapture();

                    double rate = (double)totalOutbound / 1000001;
                    double recordedRate = Math.Round(rate, 2);

                    Server.Statistics.LastMeasuredTime = DateTime.Now;
                    Server.Statistics.CostRate = recordedRate;
                }
            //}        
        }
        private static void HandleFileSendReport(string message)
        {// Finished:::27890101
            string[] fields = message.Split(":::");
            int totalOutbound = int.Parse(fields[1]);
            FileShareInfo? currentShareInfo = Server.ReceiveInfos.Values.ToList()[0];
            int estimatedDataCost = (int) (currentShareInfo.ReceiverAddresses.Length * currentShareInfo.TotalSize * Server.Statistics.CostRate);
            //if (totalOutbound < estimatedDataCost) totalOutbound = estimatedDataCost;

            Server.ReceiveInfos.Clear(); //EMPTY NOW!!!
            Server.DataUsageUntilNow += totalOutbound;

            Server.IsSubnetAvailable = true;
        }
    }
}
