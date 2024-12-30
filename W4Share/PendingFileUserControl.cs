using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace W4Share
{
    public partial class PendingFileUserControl : UserControl, IUpdatable
    {
        public PendingFileUserControl()
        {
            var info = W4ShareReceiver.Receiver.ReceiveInfo;
            InitializeComponent();
            if (info != null)
            {                
                    lbSenderInfo.Text = W4ShareStation.Station.CurrentPartnersDict[info.IPAddress].FullName
                    + " - " + W4ShareStation.Station.CurrentPartnersDict[info.IPAddress].MemberID;
                string sizeStr = "";
                int payloadSize = info.TotalSize;
                if (payloadSize < 1000)
                {
                    sizeStr = $"{payloadSize} bytes";
                }
                else if (payloadSize < 1000000)
                { double x = (double)payloadSize / 1000; sizeStr = $"{Math.Round(x, 1)} KB"; }
                else { double x = (double)payloadSize / 1000000; sizeStr = $"{Math.Round(x, 2)} MB"; }
                lbSize.Text = sizeStr;
                lbDetails.Text = info.Details;
            }
        }
        private void PendingFileUserControl_ParentChanged(object sender, EventArgs e) { }

        private void btGrantPermission_Click(object sender, EventArgs e)
        {
            Task.Run ( () =>  W4ShareReceiver.StartReceiving(W4ShareReceiver.Receiver.ReceiveInfo) );
            this.Parent.Controls.Remove(this);
        }
        public void UpdateDisplay(string instruction)
        { }
        public void ShowDialog(string instruction)
        { }

        private void btDeny_Click(object sender, EventArgs e)
        {
            FileShareInfo info = W4ShareReceiver.Receiver.ReceiveInfo;
            Task.Run(() =>
            {
                try
                {
                    using (TcpClient client = new TcpClient(info.IPAddress, info.Port))
                    {
                        using (NetworkStream networkStream = client.GetStream())
                        {
                            string acceptReply = "0\0";
                            byte[] array = Encoding.UTF8.GetBytes(acceptReply);
                            networkStream.Write(array, 0, array.Length);
                        }
                    }
                }
                catch (Exception ex) { }
                finally
                {
                    W4ShareReceiver.Receiver.IsReceiving = false;
                    W4ShareReceiver.Receiver.OnGoingTasks.Clear();
                    W4ShareReceiver.Receiver.ReceiveInfo = null;                    
                }
            });
            this.Parent.Controls.Remove(this);
        }
    }
}
