using System.Diagnostics;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace W4Share
{
    internal class Helper
    {
        public static void Unzip(string zipFilePath, string destFolderPath)
        {   if (!Directory.Exists(destFolderPath)) Directory.CreateDirectory(destFolderPath);
            ZipFile.ExtractToDirectory(zipFilePath, destFolderPath);
            File.Delete(zipFilePath);
        }
        public static string CopyToCurrentDirectory(string[] paths)
        {   Random rd = new Random();
            string tempFolderPath = Path.Combine(Directory.GetCurrentDirectory(), $"temp{rd.Next(1000,2000)}");
            if ( !Directory.Exists(tempFolderPath) ) Directory.CreateDirectory(tempFolderPath);


            foreach (string path in paths)
            {   if (File.Exists(path)) 
                {   FileInfo fi = new FileInfo(path);
                    string destFilePath = Path.Combine( tempFolderPath , fi.Name );
                    fi.CopyTo(destFilePath);
                    continue;
                } 
                // if not, it's a folder
                DirectoryInfo di = new DirectoryInfo(path);
                string folderName = di.Name;
                string destFolderPath = Path.Combine(tempFolderPath, folderName);
                    Directory.CreateDirectory(destFolderPath );
                CopyDirectory(path, destFolderPath);            
            }

            return tempFolderPath;
        }

        private static void CopyDirectory(string sourceDir, string destinationDir)
        {
            // Get information about the source directory
            DirectoryInfo dir = new DirectoryInfo(sourceDir);
            

            // Check if the source directory exists
            if (!dir.Exists)
                throw new DirectoryNotFoundException($"Source directory not found: {dir.FullName}");
            // Cache directories before we start copying
            DirectoryInfo[] dirs = dir.GetDirectories();
            
            
             Directory.CreateDirectory(destinationDir);

            // Get the files in the source directory and copy to the destination directory
            foreach (FileInfo file in dir.GetFiles())
            {   
                string targetFilePath = Path.Combine(destinationDir, file.Name);
                file.CopyTo(targetFilePath); ///////EXCEPTION HERE
            }
            
                foreach (DirectoryInfo subDir in dirs)
                {
                    string newDestinationDir = Path.Combine(destinationDir, subDir.Name);
                    CopyDirectory(subDir.FullName, newDestinationDir);
                }
            
        }
        public static string CreateZipFile(string sourceFolder)
        {
            // Paths for the folders and .zip file
            //  string currentFolder = @"D:";                // Directory.GetCurrentDirectory();
            //  string sourceFolder = Path.Combine(currentFolder, @"openjfx-17.0.11_windows-x64_bin-sdk");
            //  string zipFilePath = Path.Combine(currentFolder, "tempZip.zip");
            //  

            // Create a .zip file from MyOldFolder
            DirectoryInfo di = new DirectoryInfo(sourceFolder);
            string sourceFolderName = di.Name;
            string zipFilePath = Path.Combine(di.Parent.FullName, $"{sourceFolderName}.zip");
            if (File.Exists(zipFilePath)) File.Delete(zipFilePath);
            ZipFile.CreateFromDirectory(sourceFolder, zipFilePath);
            Directory.Delete(sourceFolder, true);
            return zipFilePath;

            // Optionally delete the .zip file after extraction
            // File.Delete(zipFilePath);
        }
        private async Task<byte[]> ReceiveDataAsync(TcpClient client)
        {
            using (NetworkStream networkStream = client.GetStream())
            {
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    byte[] buffer = new byte[8192]; // Buffer size (8 KB)
                    int bytesRead;

                    // Read data until the connection is closed
                    while ((bytesRead = await networkStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                    {   
                        // Write the bytes to the MemoryStream
                        memoryStream.Write(buffer, 0, bytesRead);
                        bytesRead.ToString();
                    }

                    // Return the byte array from the MemoryStream
                    return memoryStream.ToArray();
                }
            }
        }
        public static async Task<string> ReceiveMessageAsync(NetworkStream networkStream)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                byte[] buffer = new byte[4096]; // Buffer size (8 KB)
                int bytesRead;

                // Read data until the connection is closed
                while (true)
                {
                    bytesRead = await networkStream.ReadAsync(buffer, 0, buffer.Length);

                    memoryStream.Write(buffer, 0, bytesRead);
                    if (buffer[bytesRead - 1] == 0) break;
                }

                // Return the byte array from the MemoryStream
                byte[] array = memoryStream.ToArray();
                string rcvdMes = Encoding.UTF8.GetString(array, 0, array.Length - 1); // ignore the null terminator \0
                return rcvdMes;
            }
        }
        public static string ReadEachByteTillNull(NetworkStream networkStream)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                byte[] buffer = new byte[1];
                // Read data until the connection is closed
                while (true)
                {
                    buffer[0] =(byte) networkStream.ReadByte();

                    memoryStream.Write(buffer,0,1);
                    if (buffer[0] == 0) break;
                }

                // Return the byte array from the MemoryStream
                byte[] array = memoryStream.ToArray();
                string rcvdMes = Encoding.UTF8.GetString(array, 0, array.Length - 1); // ignore the null terminator \0
                return rcvdMes;
            }
        }



        public static TcpListener GetTcpListener(int startingPort, string IPv4Addr)
        {
            int port = startingPort;
            TcpListener? listener = null;
            bool bound = false;

            while (!bound && port <= 65535) // Ports range from startingPort to 65535
            {
                try
                {
                    listener = new TcpListener(IPAddress.Parse(IPv4Addr), port);
                    listener.Start(); // Attempt to bind and start listening
                    bound = true; // Success
                    Console.WriteLine($"Successfully bound to port {port}");
                }
                catch (SocketException)
                {
                    Console.WriteLine($"Port {port} is in use. Trying the next port...");
                    port++; // Increment port if binding fails
                }
            }

            if (!bound)
            {
                return null;
            }
            else
            {
                return listener;
            }
        }
        public static bool IsValidListener(string IPAddr, int port)
        { try
            {   using (TcpClient client = new TcpClient(IPAddr, port))  {   return true;   }         }
            catch (Exception e)     {     return false;    }    }
        public static void SendMessageNoReply(string IPAddr, int port, string message)
        {   
            /*try
            {*/
                // Create a TcpClient and connect to the server
                using (TcpClient client = new TcpClient(IPAddr, port))
                {
                    // Convert the message to bytes
                    byte[] data = Encoding.UTF8.GetBytes(message);
                    // Get the network stream
                    NetworkStream stream = client.GetStream();
                    // Send the message
                    stream.Write(data, 0, data.Length);
                    // Close the stream
                    stream.Close();
                    client.Close();
                }
            //}
            /*catch (Exception e)
            {
                Console.WriteLine("Broadcast to all Error: " + e.Message);
            }*/
        }
        
        public static async Task<string?> SendMessageWithReply(string IPAddr, int port, string message)
        {
            string reply = null;
           /* try
            {*/
                // Create a TcpClient and connect to the server
                using (TcpClient client = new TcpClient(IPAddr, port))
                {
                    // Convert the message to bytes
                    byte[] data = Encoding.UTF8.GetBytes(message);
                    // Get the network stream
                    NetworkStream stream = client.GetStream();
                    // Send the message
                    stream.Write(data, 0, data.Length);
                    // Close the stream
                    reply = await ReceiveMessageAsync(stream); 
                    stream.Close();
                    client.Close();
                }
            /* }
             catch (Exception e)
             {
                 Console.WriteLine("Broadcast to all Error: " + e.Message);
             }*/
            return reply;
        }

        public static string? GetWifiIPv4Address()
        {
            // Get all network interfaces
            var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
            // Find the wireless network interface
            var wirelessInterface = networkInterfaces
                .FirstOrDefault(ni => ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211
                && ni.OperationalStatus == OperationalStatus.Up);
            if (wirelessInterface != null) 
            {
                // Get the IP properties of the interface
                IPInterfaceProperties ipProperties = wirelessInterface.GetIPProperties();
                // Get the IPv4 address of the interface
                IPAddress? ipv4Address = ipProperties.UnicastAddresses
                    .FirstOrDefault(ip => ip.Address.AddressFamily == AddressFamily.InterNetwork)?.Address;
                if (ipv4Address != null) return ipv4Address.ToString();
                else return null;
            }
            else return null;
        }
        
/*        private static string GetCurrentWifiNetworkName()
        {
            // Get all network interfaces
            var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces();

            // Look for a wireless network interface that is operational (up)
            foreach (var ni in networkInterfaces)
            {
                // Check if it's a Wi-Fi interface and is operational
                if (ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 && ni.OperationalStatus == OperationalStatus.Up)
                {
                    // For Wi-Fi interfaces, you can use the NetworkInterface's description or other properties.
                    // However, to get the SSID (Wi-Fi network name), you may need additional platform-specific code.

                    // For Windows, we can use the "netsh" command to get the current SSID
                    return GetWifiSSID();
                }
            }

            return null; // No Wi-Fi interface found or no active Wi-Fi network
        }*/
        public static void HandleConnectivityLoss()
        {
            
            bool isServer = W4ShareStation.Station.IsServer;
            if (isServer) W4ShareServer.StopServer();
            W4ShareReceiver.InitializeReceiver();
            W4ShareSender.InitializeSender();
            W4ShareStation.StartStation();
            Control currentContentScreen = (Control)ContentAreaTracker.StationContentArea;
            if (currentContentScreen != null)
            {
                Panel parent = (Panel)currentContentScreen.Parent;
                if (parent != null)
                {
                    parent.Invoke(() =>
                    {
                        parent.Controls.Clear();
                        var uc = new BlankMutiPurposeUserControl("Bạn hiện không có kết nối mạng.");
                        parent.Controls.Add(uc);
                        ContentAreaTracker.StationContentArea = uc;
                    });
                }
            }
            Control currentServerScreen = (Control)ContentAreaTracker.ServerContentArea;
            if (currentServerScreen != null && isServer)
            {
                Panel parent = (Panel)currentServerScreen.Parent;
                if (parent != null)
                {
                    parent.Invoke(() =>
                    {
                        parent.Controls.Clear();
                        var uc = new BlankMutiPurposeUserControl("Bạn hiện không có kết nối mạng.");
                        parent.Controls.Add(uc);
                        ContentAreaTracker.StationContentArea = uc;
                    });
                }
            }

        }
        public static void HandleUnreachableServer()
        {

            W4ShareReceiver.InitializeReceiver();
            W4ShareSender.InitializeSender();
            W4ShareStation.StartStation();
            Control currentContentScreen = (Control)ContentAreaTracker.StationContentArea;
            
            if (currentContentScreen != null)
            {
                Panel parent = (Panel)currentContentScreen.Parent;
                if (parent != null)
                {
                    parent.Invoke(() =>
                    {
                        parent.Controls.Clear();
                        var uc = new BlankMutiPurposeUserControl("Mất kết nối với server.\nMọi hoạt động đều bị vô hiệu hóa!");
                        parent.Controls.Add(uc);
                        ContentAreaTracker.StationContentArea = uc;
                    });
                }
            }
        }

        // This method runs "netsh wlan show interfaces" to get the SSID on Windows
        /*private static string GetWifiSSID()
        {
            var startInfo = new System.Diagnostics.ProcessStartInfo("netsh", "wlan show interfaces")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            var process = System.Diagnostics.Process.Start(startInfo);
            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            // Parse output to extract the SSID
            var ssidLine = output.Split('\n').FirstOrDefault(line => line.Contains("SSID"));
            if (ssidLine != null)
            {
                var ssid = ssidLine.Split(':')[1].Trim();
                return ssid;
            }
            return null;
        }*/
        public static void OpenFolderInExplorer(string folderPath)
        {
            Process.Start(@"C:\Windows\explorer.exe", folderPath);
        }
    }
}
