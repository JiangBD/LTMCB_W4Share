using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace W4Share
{
    internal class W4ShareStation
    {
        private static W4ShareStation? station;
        private static readonly object stationLock = new object();
        public static W4ShareStation Station
        {
            get { lock (stationLock) { return station; } }
            private set { lock (stationLock) { station = value; } }
        }

        public W4ShareMemberInfo ThisDevice {  get; set; }
                
        public W4ShareMemberInfo ServerInfo { get; set; } // // must be initialized
        public bool IsServer { get; set; }// must be initialized
        public bool HasServer { get; set; }// must be initialized
        
        public Dictionary<string,W4ShareMemberInfo> CurrentPartnersDict { get; set; } // Currently, IPv4 -> MemberInfo
        
        public Dictionary <string, W4ShareMemberInfo> AllPartnersDict { get; set; } // All (current + previous) , MemberId -> MemberInfo
        public List<History> Histories { get; set; }
      //  public bool IsBusy {  get ;  set ; }
        public bool IsWifiDisrupted { get; set; }
  //      public IUpdatable CurrentIUpdatable { get; set; } //The UserControl currently displayed in the main content Panel
        public TcpListener? TCPListener { get; set; } //must be initialized
        private W4ShareStation() { }
        public static void StartStation()
        {
            if (Station == null)
            {
                Station = new();
                Station.ThisDevice = DatabaseAccessor.LoadThisDevice();

                Station.ServerInfo = new();
                Station.IsServer = false;
                Station.HasServer = false;
                Station.CurrentPartnersDict = new Dictionary<string, W4ShareMemberInfo>();
                Task.Run(async () =>
                {
                    string? IPAddr = Helper.GetWifiIPv4Address();
                    Station.TCPListener = IPAddr != null ? Helper.GetTcpListener(65001, IPAddr) : null;
                    if (Station.TCPListener != null)
                    {
                        var listener = Station.TCPListener;
                        Station.ThisDevice.IPAddress = IPAddr;
                        Station.ThisDevice.ListenPort = ((IPEndPoint)listener.LocalEndpoint).Port;
                        while (true)
                        {
                            TcpClient server = await listener.AcceptTcpClientAsync();
                            IPEndPoint endpoint = (IPEndPoint)server.Client.RemoteEndPoint;

                            // Handle client connection asynchronously
                            _ = HandleServer(server);
                        }

                    }
                });
                Station.LoadDataFromDatabase();
            }
            else
            {           
                

                Station.ServerInfo = new();
                Station.IsServer = false;
                Station.HasServer = false;
                Station.CurrentPartnersDict = new Dictionary<string, W4ShareMemberInfo>();

            }
        }
        private static async Task HandleServer(TcpClient server)
        {
            NetworkStream stream = server.GetStream();
            try
            {
                // Start sending and receiving in parallel
                string message = await Helper.ReceiveMessageAsync(stream);

                HandleMessage(message, server);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error handling server :   {e.Message}  {e.GetType().ToString()}");
            }
        }
        private static void HandleMessage(string message, TcpClient server)
        {
            try
            {
                if (message[0] == '1') { HandleJoinReply(message); }
                if (message[0] == '3') { HandleNewMemberEntry(message); }
                if (message[0] == '4') { HandleMemberExit(message); }
                if (message[0] == '5') { W4ShareSender.HandleFileSendReply(message); }
                if (message[0] == '6') { W4ShareReceiver.HandleReceiveInvitation(message); }
            }
            catch (SocketException soex) { }
            catch (Exception e)
            { if (e.GetType() != typeof(SocketException)) { /*DO SOMETHING HERE, IT'S NOT A SOCKETEXCEPTION */  } }
            finally { server.Close(); }

        }
        private static void HandleJoinReply(string serverMessage)
        {//1:::1:::jsonStr<MemberInfo>
            if (!Station.IsServer)
            {
                string[] fields = serverMessage.Split(":::");
                if (fields[1].Equals("1"))
                {
                    Dictionary<string, W4ShareMemberInfo> memberInfoDict = JsonSerializer.Deserialize<Dictionary<string, W4ShareMemberInfo>>(fields[2]);
                    W4ShareStation.Station.CurrentPartnersDict = memberInfoDict;
                    W4ShareMemberInfo serverinfo = new W4ShareMemberInfo();
                    foreach (W4ShareMemberInfo member in memberInfoDict.Values)
                        if (member.IPAddress.Equals(W4ShareStation.station.ServerInfo.IPAddress))
                        {
                            Station.ServerInfo.MemberID = member.MemberID;
                            Station.ServerInfo.FullName = member.FullName;
                            Station.ServerInfo.Details = member.Details;

                            break;
                        }
                    Task.Run(() => {
                        foreach (W4ShareMemberInfo member in memberInfoDict.Values)
                        if (!member.IPAddress.Equals(Station.ThisDevice.IPAddress) && !Station.AllPartnersDict.ContainsKey(member.MemberID))
                        {
                            Station.AllPartnersDict.Add(member.MemberID, member);
                            DatabaseAccessor.InsertPartner(member) ;
                        }            
                        });

                    Station.HasServer = true;
                    ContentAreaTracker.StationContentArea.UpdateDisplay("joingranted");
                    ContentAreaTracker.StationContentArea.ShowDialog("joingranted");
                }
                else ContentAreaTracker.StationContentArea.ShowDialog("joindenied");
            }
        }
        private static void HandleNewMemberEntry(string serverMessage)
        {// "3:::jsonNewMember
            string[] fields = serverMessage.Split(":::");
            W4ShareMemberInfo newMember = JsonSerializer.Deserialize<W4ShareMemberInfo>(fields[1]);
            Station.CurrentPartnersDict.Add(newMember.IPAddress, newMember);
            if (!Station.AllPartnersDict.ContainsKey(newMember.MemberID))
            {
                Station.AllPartnersDict.Add(newMember.MemberID, newMember);
                DatabaseAccessor.InsertPartner(newMember) ;            
            }

        }
        private static void HandleMemberExit(string serverMessage)
        {//4:::IPAddress
            string[] fields = serverMessage.Split(":::");
            string IPAddr = fields[1];
            Station.CurrentPartnersDict.Remove(IPAddr);
        }
        
        private void LoadDataFromDatabase()
        {
            Task.Run(() =>
            {
                LoadPreviousPartners();
                LoadHistories();
            });
        }
        private void LoadPreviousPartners()
        {            
            this.AllPartnersDict = new Dictionary<string, W4ShareMemberInfo>();
                List<W4ShareMemberInfo> oldPartners = DatabaseAccessor.LoadAllPartners();
                foreach (W4ShareMemberInfo partner in oldPartners) 
                    AllPartnersDict.Add(partner.MemberID, partner);
                    
        }
        private void LoadHistories()
        {           
            this.Histories = DatabaseAccessor.LoadHistories();  
        }

    }

}
