using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace W4Share
{
    internal class W4ShareReceiver
    {
        private static W4ShareReceiver receiver;
        private static readonly object receiverLock = new object();
        public static W4ShareReceiver? Receiver
        {
            get { lock (receiverLock) { return receiver; } }
            private set { lock (receiverLock) { receiver = value; } }
        }
        public FileShareInfo? ReceiveInfo { get; set; }
        public bool IsReceiving { get; set; }

        public Dictionary<string, W4ShareTask>? OnGoingTasks
        {
            get; private set;
        }
        public static void InitializeReceiver()
        {
            if (Receiver == null)
            {
                receiver = new W4ShareReceiver();
                receiver.OnGoingTasks = new();
                Receiver.IsReceiving = false;
                Receiver.ReceiveInfo = null;
            }
            else // Receiver.IsReceiving
            {
                Receiver.IsReceiving = false;
                Receiver.OnGoingTasks.Clear();
                Receiver.ReceiveInfo = null;
            }

        }
        public static async Task StartReceiving(FileShareInfo info)
        {
            byte[] receivedByteArray = [1];
            try
            {                        
               using (TcpClient client = new TcpClient(info.IPAddress, info.Port))
                {
                    Receiver.IsReceiving = true;
                    W4ShareTask receiveTask = new()
                    {
                        TotalSize = info.TotalSize,
                        ReceivedBytes = 0,
                        TcpClientRef = new WeakReference<TcpClient>(null),
                        Status = "ongoing",
                        Details = info.Details,
                        PartnerInfo = W4ShareStation.Station.CurrentPartnersDict[info.IPAddress]
                    };
                    Receiver.OnGoingTasks.Add(info.IPAddress, receiveTask);
                    int totalSize = info.TotalSize;
                    receiveTask.TcpClientRef.SetTarget(client);
                    using (NetworkStream networkStream = client.GetStream())
                    {   
                        string acceptReply = "1\0";
                        byte[] array = Encoding.UTF8.GetBytes(acceptReply);
                        networkStream.Write(array, 0, array.Length);
                        using (MemoryStream memoryStream = new MemoryStream())
                        {
                            byte[] buffer = new byte[130000]; // Buffer size (130 KB)
                            int bytesRead;
                            int receivedBytesCount = 0;
                            // Read data until the connection is closed
                            while (receivedBytesCount < totalSize)
                            {
                                bytesRead = await networkStream.ReadAsync(buffer, 0, buffer.Length);
                                // Write the bytes to the MemoryStream
                                memoryStream.Write(buffer, 0, bytesRead);
                                receiveTask.ReceivedBytes += bytesRead;
                                receivedBytesCount += bytesRead;
                                long progress = ((long) receivedBytesCount * 100 / totalSize);
                                ContentAreaTracker.StationContentArea.UpdateDisplay($"progress:::{info.IPAddress}:::{progress}");
                                string receivedBytesCountReply = receivedBytesCount.ToString() + "\0";
                                byte[] replyBytes = Encoding.UTF8.GetBytes(receivedBytesCountReply);
                                networkStream.Write(replyBytes, 0, replyBytes.Length);
                               // networkStream.Flush();
                            }

                            // Return the byte array from the MemoryStream
                            receivedByteArray = memoryStream.ToArray();
                        }
                    }
                }
                if (receivedByteArray.Length == info.TotalSize)
                {
                    Random rd = new();
                    string zipFileName = $"received{rd.Next(10, 20)}.zip";
                    File.WriteAllBytes(zipFileName, receivedByteArray);
                    string receivedFolderName = @$"Đã nhận {DateTime.Now.Day}_{DateTime.Now.Month}_{DateTime.Now.Year} {DateTime.Now.Hour}h{DateTime.Now.Minute}";
                    Helper.Unzip(zipFileName, receivedFolderName);
                    await Task.Delay(120);
                    Helper.OpenFolderInExplorer(receivedFolderName);
                    DateTime now = DateTime.Now;
                    string dateTimeStr = $"{now.Day} {now.Month} {now.Year} {now.Hour}:{now.Minute}";

                    string fullFolderPath = Path.Combine(Directory.GetCurrentDirectory(),receivedFolderName);

                    History history = new History()
                    {
                        PartnerId = W4ShareStation.Station.CurrentPartnersDict[info.IPAddress].MemberID,
                        Time = dateTimeStr,
                        Details = Receiver.ReceiveInfo.Details,
                        Send = 0,
                        Directory = fullFolderPath
                    };                    
                    W4ShareStation.Station.Histories.Add(history);
                    _ =  Task.Run(() => DatabaseAccessor.InsertHistory(history));

                }
                else ContentAreaTracker.StationContentArea.ShowDialog("corruptpayload");
                
            }
            catch (Exception ex)//HANDLE CONNECTION LOSS
            {
                Type type = ex.GetType();
                if (type == typeof(SocketException) || type == typeof(IOException) || type == typeof(ObjectDisposedException))
                {
                    Console.WriteLine($"Error while receiving: {ex.GetType().ToString()} -> {ex.Message} + {ex.StackTrace}");
                    string IPAddr = info.IPAddress;
                    if (Helper.GetWifiIPv4Address() == null) { Helper.HandleConnectivityLoss(); }
                    
                    else if (Helper.IsValidListener(IPAddr
                        , W4ShareStation.Station.CurrentPartnersDict[IPAddr].ListenPort))
                     Receiver.OnGoingTasks[IPAddr].Status = "canceled";                    
                    else
                    {
                        Helper.SendMessageNoReply(W4ShareStation.Station.ServerInfo.IPAddress
                        , W4ShareStation.Station.ServerInfo.ListenPort, $"4:::{IPAddr}\0");
                        Receiver.OnGoingTasks[IPAddr].Status = "failure";                        
                    }
                }
            } 
            finally 
            {
                Receiver.IsReceiving = false;
                Receiver.OnGoingTasks.Clear();
                Receiver.ReceiveInfo = null;
            }
        }
        public static void CancelAllTasks()
        {
            /* foreach (W4ShareTask task in Receiver.OnGoingTasks.Values)
             { task.Status = "cancel"; W4ShareStation.Station.CurrentIUpdatable.UpdateDisplay($"canceledtask::{task.SenderInfo.IPAddress}"); }*/
        }
        public static void HandleReceiveInvitation(string message)
        {// 6:::jsonReceiveInfo
            string[] fields = message.Split(":::");   
            Receiver.ReceiveInfo = JsonSerializer.Deserialize<FileShareInfo>(fields[1]);
        }        
    }
}
