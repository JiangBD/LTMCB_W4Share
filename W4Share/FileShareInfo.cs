using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace W4Share
{
    public class FileShareInfo
    {   public FileShareInfo() { }
        public string IPAddress { get; set; }
        public int Port { get; set; }
        public int TotalSize { get; set; }
        public string Details { get; set; } // Bài 6.mp4 | Bài 8.mp4 | Đáp số.rar
        public string[] ReceiverAddresses { get; set; }
        private int zippingProgress { get; set; }
        private readonly object zippingProgressLock = new object();
        public int ZippingProgress { get { lock (zippingProgressLock) { return zippingProgress; } }
            set { lock (zippingProgressLock) { zippingProgress = value; } } }
        public string ZipFilePath {  get; set; }
        public void Reset()
        { IPAddress = null; Port = -1; TotalSize = 0; Details = null; ReceiverAddresses = null; ZipFilePath = null; }
    }
}
