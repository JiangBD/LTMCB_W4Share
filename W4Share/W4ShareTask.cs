
using System.Net.Sockets;

namespace W4Share
{
    public class W4ShareTask
    {       // initialize: receivedBytes, TotalSize, IPAddress, Status
        
        private int receivedBytes;
        
        public int TotalSize { get; set; }
        private static readonly object receivedBytesLock = new object();
        public int ReceivedBytes { get { lock (receivedBytesLock) { return receivedBytes; } } set { lock (receivedBytesLock) { receivedBytes = value; } }  }
        
       public W4ShareMemberInfo PartnerInfo { get; set; } //only IP address and port, only for a W4ShareReceiver               
        public WeakReference<TcpClient> TcpClientRef { get; set; }
        private string? status;
        private static readonly object statusLock = new object();
        public string Status { get { lock (statusLock) { return status; } } set { lock (statusLock) { status = value; } } } 
        // "success"  "failure"  "canceled"  "ongoing"
        public string Details { get; set; } // bài 7.mp4 | đáp số.zip | Sao lưu | Listening Part 7.mp3
    }
}
