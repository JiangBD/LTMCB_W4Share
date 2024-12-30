
using System.Net;
using System.Net.Sockets;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;
using System.Net.NetworkInformation;
using System;
namespace W4Share
{
    internal class W4ShareSender
    {
        private static W4ShareSender sender;
        private static readonly object senderLock = new object();
        public static W4ShareSender? Sender
        {
            get { lock (senderLock) { return sender; } }
            private set { lock (senderLock) { sender = value; } }
        }
        public bool IsSending { get; set; } 
        public TcpListener? SendListener;
        public FileShareInfo? SendInfo { get; set; }
        public bool IsWaitingForSendPermission { get; set; }
        public Dictionary<string, W4ShareTask>? OnGoingTasks
        {
            get; private set;
        }
        public bool IsZipping {  get; set; }
        public CountdownEvent Counter;

        public static void InitializeSender()
        {
            if (Sender == null)
            {
                Sender = new W4ShareSender();
                Sender.OnGoingTasks = new();
                Sender.SendListener = null;
                Sender.IsSending = false;
                Sender.IsZipping = false;
                Sender.SendInfo = new();
            }
            else
            {//            
                Sender.OnGoingTasks.Clear();
                DisposeSendListener();
                Sender.IsSending = false;
                Sender.IsZipping = false;
                Sender.SendInfo.Reset();
            }
        }
        public static bool AllTasksFinished()
        {           
            foreach (var task in Sender.OnGoingTasks.Values) if (task.Status.Equals("ongoing")) return false;            
            return true;    
        }
        private static void StartWaitingForReceivers(string zipFilePath)
        {   
            byte[] zipFileBytes = File.ReadAllBytes(zipFilePath);
            string? thisIPAddr = Helper.GetWifiIPv4Address();
            if (string.IsNullOrEmpty(thisIPAddr))
            { Helper.HandleConnectivityLoss(); return; }
            Task.Run( async () =>
            {
                TcpListener listener = Sender.SendListener;  
                try
                {                                     

                    while (true)
                    {
                        // Waiting for receivers...
                        TcpClient receiver = await listener.AcceptTcpClientAsync();
                        
                        IPEndPoint endpoint = (IPEndPoint)receiver.Client.RemoteEndPoint;
                        string remoteIPAddr = endpoint.Address.ToString();
                        if (!Sender.OnGoingTasks.ContainsKey(remoteIPAddr) || !Sender.OnGoingTasks[remoteIPAddr].Status.Equals("ongoing"))
                        { receiver.Close(); continue; }
                        Console.WriteLine($"Receiver connected at: " + ((IPEndPoint)receiver.Client.RemoteEndPoint).Address.ToString());
                        // send payload asynchronously
                        Sender.OnGoingTasks[remoteIPAddr].TcpClientRef.SetTarget(receiver);
                        _ = SendFile(receiver, zipFileBytes);
                    }                    
                }
                catch (Exception ex)
                { }
                finally {        }
            });            
        }
        public static async Task SendFile(TcpClient receiver, byte[] zipFileBytes)
        {   if (!TrafficTracker.IsCapturing)
                TrafficTracker.StartCapture(NetworkInterfaceType.Wireless80211, W4ShareStation.Station.ThisDevice.IPAddress, null);
           // TrafficTracker.StartCapture(NetworkInterfaceType.Ethernet, W4ShareStation.Station.ThisDevice.IPAddress, null);
            string IPAddr = "";
            try
            {
                IPAddr = ((IPEndPoint)receiver.Client.RemoteEndPoint).Address.ToString();
                NetworkStream stream = receiver.GetStream();
                string receiverChoice = await Helper.ReceiveMessageAsync(stream);
                W4ShareTask sendTask = Sender.OnGoingTasks[IPAddr];
                if (receiverChoice.Equals("0"))   // Receiver clicks "Refuse" button
                {
                    sendTask.Status = "canceled";
                    if (AllTasksFinished()) FinishSending();
                    ContentAreaTracker.StationContentArea.UpdateDisplay($"canceled:::{IPAddr}");
                    return;
                }
                Console.WriteLine($"Receiver starts receiving file..." + sendTask.TotalSize.ToString());
                _ = stream.WriteAsync(zipFileBytes, 0, zipFileBytes.Length);
                int totalSize = sendTask.TotalSize;
                int totalBytesSent = 0;
                while (totalBytesSent < totalSize)
                {
                    totalBytesSent = int.Parse(( Helper.ReadEachByteTillNull(stream)));
                  //  Console.WriteLine($"Total sent so far: {totalBytesSent}");
                    int progress = (int)((long)totalBytesSent * 100 / totalSize);
                    sendTask.ReceivedBytes = totalBytesSent;
                    ContentAreaTracker.StationContentArea.UpdateDisplay($"progress:::{IPAddr}:::{progress}");
                }

                Sender.OnGoingTasks[IPAddr].Status = "success";                
                DateTime now = DateTime.Now;
                string dateTimeStr = $"{now.Day} {now.Month} {now.Year} {now.Hour}:{now.Minute}";
                History history = new History()
                { PartnerId = W4ShareStation.Station.CurrentPartnersDict[IPAddr].MemberID, Time = dateTimeStr, Details = sendTask.Details,
                     Send = 1, Directory =  " "              };

                if (AllTasksFinished()) FinishSending();

                _ = Task.Run(() => DatabaseAccessor.InsertHistory(history));
                W4ShareStation.Station.Histories.Add(history);
            }
            catch (Exception ex)
            {
                Type type = ex.GetType();
                if (type == typeof(SocketException) || type == typeof(IOException) || type == typeof(ObjectDisposedException))
                {
                    if (Helper.GetWifiIPv4Address() == null) { Helper.HandleConnectivityLoss(); return; }
                    if (Helper.IsValidListener(IPAddr
                        , W4ShareStation.Station.CurrentPartnersDict[IPAddr].ListenPort))
                    {
                        Sender.OnGoingTasks[IPAddr].Status = "canceled";
                        if (AllTasksFinished()) FinishSending();
                        ContentAreaTracker.StationContentArea.UpdateDisplay($"canceled:::{IPAddr}");
                    }
                    else
                    {
                        Helper.SendMessageNoReply(W4ShareStation.Station.ServerInfo.IPAddress
                        , W4ShareStation.Station.ServerInfo.ListenPort, $"4:::{IPAddr}\0");
                        Sender.OnGoingTasks[IPAddr].Status = "failure";
                        ContentAreaTracker.StationContentArea.UpdateDisplay($"failure:::{IPAddr}");
                        if (AllTasksFinished()) FinishSending();
                    }
                }
            }
            finally { /*if (AllTasksFinished()) FinishSending(); */}
        }
        public static void CreateSendTasks()
        {
            foreach (string receiverAddress in Sender.SendInfo.ReceiverAddresses)
            {
                var task = new W4ShareTask()
                {
                    TotalSize = Sender.SendInfo.TotalSize,
                    ReceivedBytes = 0,
                    TcpClientRef = new WeakReference<TcpClient>(null),
                    Status = "ongoing",
                    Details = Sender.SendInfo.Details,
                    PartnerInfo = W4ShareStation.Station.CurrentPartnersDict[receiverAddress]
                };
                Sender.OnGoingTasks.Add(receiverAddress, task);            
            }
        }
/*        public static void CancelAllTasks()
        {
            foreach (W4ShareTask task in Sender.OnGoingTasks.Values)
            { *//*task.Status = "cancel"; W4ShareStation.Station.CurrentIUpdatable.UpdateDisplay($"canceledtask::{); *//*}
            try
            { *//*TcpListener listener = Sender.SendListenerRef.TryGetTarget;
              if (listener != null) {  listener.Dispose(); Sender.SendListener = null;*//* 
            
            }
            catch(Exception ex) { }
        }*/
        public static async Task RequestSendPermission(string[] paths)
        {
            Sender.IsZipping = true;
            Task<string> zippingTask = Task.Run(() =>
            {
                string tempFolderPath = Helper.CopyToCurrentDirectory(paths);
                string zipFilePath = Helper.CreateZipFile(tempFolderPath);
                //  Sender.SendInfo.ZipFilePath = zipFilePath;
                Sender.IsZipping = false; 
                return zipFilePath;
            });
            
            Task timerTask = Task.Run(async () =>
            {
                for (int i = 1; i <= 16; i++)
                {
                    await Task.Delay(1000);
                    int progress = i * 100 / 16;
                    if (zippingTask.IsCompleted) { break; }

                    ContentAreaTracker.StationContentArea.UpdateDisplay($"zippingprogress:::{progress}");                    
                     
                }
                Sender.IsZipping = false;
            });
            
            Task finishedFirst = await Task.WhenAny(timerTask, zippingTask);
            if (finishedFirst == zippingTask)
            {// zipping finishes within 6 seconds
                Sender.SendInfo.ZipFilePath = await zippingTask;  
                if ((new FileInfo(Sender.SendInfo.ZipFilePath).Length) <= 190000000)
                {
                    /*CountdownEvent countdownEvent = new CountdownEvent(1);
                    Sender.Counter = countdownEvent;*/
                    await Task.Run ( () => ContentAreaTracker.StationContentArea.ShowDialog("choosereceivers"));
                    //countdownEvent.Wait();                   
                        
                    if (string.IsNullOrEmpty(Sender.SendInfo.ReceiverAddresses[0]))
                       {
                        File.Delete(Sender.SendInfo.ZipFilePath);
                         Sender.SendInfo.Reset();
                         return;
                        }
                    Sender.Counter = null;      
                    

                    TcpListener? listener = null;
                    try
                    { listener = Helper.GetTcpListener(59001, Helper.GetWifiIPv4Address()); }
                    catch (Exception ex) { } /////// HANDLE CONNECTIVITY LOSS / UNREACHABLE SERVER HERE

                    Sender.SendListener = listener; //PRESUME THE GetTcpListener() succeeds ???


                    //StartWaitingForReceivers(Sender.SendInfo.ZipFilePath);
                    string IPAddress = W4ShareStation.Station.ThisDevice.IPAddress;
                    int fileSendPort = ((IPEndPoint)listener.Server.LocalEndPoint).Port;
                    Sender.SendInfo.IPAddress = IPAddress;
                    Sender.SendInfo.Port = fileSendPort;
                    Sender.SendInfo.TotalSize = (int)(new FileInfo(Sender.SendInfo.ZipFilePath)).Length;
                    StringBuilder sb = new StringBuilder();
                    foreach (var path in paths)
                    {
                        if (File.Exists(path)) sb.Append((new FileInfo(path).Name) + " | ");
                        else sb.Append((new DirectoryInfo(path).Name) + " | ");
                    }
                    string details = sb.ToString().Substring(0, sb.Length - 3);
                    Sender.SendInfo.Details = details;
                    FileShareInfo receiveInfo = new FileShareInfo()
                    {
                        IPAddress = IPAddress,
                        Port = fileSendPort,
                        TotalSize = Sender.SendInfo.TotalSize,
                        Details = details,
                        ReceiverAddresses = Sender.SendInfo.ReceiverAddresses
                    };
                    string jsonStr = JsonSerializer.Serialize(receiveInfo);
                    try
                    {
                        Helper.SendMessageNoReply
                            (W4ShareStation.Station.ServerInfo.IPAddress, W4ShareStation.Station.ServerInfo.ListenPort, $"5:::{jsonStr}\0");
                        Sender.IsWaitingForSendPermission = true;

                    }// HANDLE CONNECTIVITY LOSS / UNREACHABLE SERVER AGAIN
                    catch (Exception ex) { }

                }
                else 
                {
                    File.Delete(Sender.SendInfo.ZipFilePath);
                    Sender.SendInfo.Reset();
                    ContentAreaTracker.StationContentArea.ShowDialog("hitssizelimit");                
                }
            }
            else
            { // taking too long, maybe size too big ???
              _ =  Task.Run(async () =>
                {
                    string zipFilePath = await zippingTask;
                    File.Delete(zipFilePath);
                });
                Sender.SendInfo.Reset();
                ContentAreaTracker.StationContentArea.ShowDialog("hitssizelimit2");
            }
        }
        public static void FinishSending()
        {
            int totalOutbound = 0;
            if (TrafficTracker.IsCapturing) totalOutbound = TrafficTracker.StopCapture();
            try
            {
                string fileSendReport = $"Finished:::{totalOutbound}\0";
                Helper.SendMessageNoReply
                    (W4ShareStation.Station.ServerInfo.IPAddress, W4ShareStation.Station.ServerInfo.ListenPort, fileSendReport);
            }
            catch (Exception ex) { /*Helper.HandleUnreachableServer();  */ }
            finally { Sender.IsSending = false; Sender.OnGoingTasks.Clear(); DisposeSendListener();
                Console.WriteLine("Finished sending...");
            }

        }
        public static void HandleSendRequestGranted()
        {
            CreateSendTasks();
            StartWaitingForReceivers(Sender.SendInfo.ZipFilePath);            
            Sender.IsWaitingForSendPermission = false;
            Sender.IsSending = true;
            File.Delete(Sender.SendInfo.ZipFilePath);
            Sender.SendInfo.Reset();
        }
        private static void DisposeSendListener()
        {
            if (Sender.SendListener != null)
            {
                Sender.SendListener.Dispose();
                Sender.SendListener = null;
            }
        }
        public static void HandleSendRequestDenied()
        {
            File.Delete(Sender.SendInfo.ZipFilePath);
            Sender.SendInfo.Reset();
            Sender.IsWaitingForSendPermission = false;
            Sender.IsSending = false;
            DisposeSendListener();
        }
        public static void HandleFileSendReply(string serverMessage)
        {// 5:::<1 or 0>
            string[] fields = serverMessage.Split(":::");
            if (fields[1].Equals("1"))
            {// SERVER HAS ACCEPTED
                HandleSendRequestGranted();
                ContentAreaTracker.StationContentArea.ShowDialog("sendgranted");
            }
            else
            {// DENIED
                HandleSendRequestDenied();
                ContentAreaTracker.StationContentArea.ShowDialog("senddenied");

            }
        }
    }
}

/*
 ManualResetEvent resetEvent = new ManualResetEvent(false);
CountdownEvent countdown = new CountdownEvent(3);*/