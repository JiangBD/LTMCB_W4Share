using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace W4Share
{
    public partial class PendingSendRequestUserControl : UserControl
    {
        private FileShareInfo receiveInfo;
        public PendingSendRequestUserControl()
        {
            InitializeComponent();
        }
        public PendingSendRequestUserControl(FileShareInfo info)
        {
            receiveInfo = info;
            InitializeComponent();
            lbSenderInfo.Text = W4ShareServer.Server.CurrentMembers[info.IPAddress].FullName
                + " - " + W4ShareServer.Server.CurrentMembers[info.IPAddress].MemberID;
            string sizeStr = "";           
            int payloadSize = info.TotalSize;
            double estimation = Math.Round
                   ((((double)payloadSize / 1000000) * W4ShareServer.Server.Statistics.CostRate * info.ReceiverAddresses.Length), 2);
            if (payloadSize < 1000)
            {
                sizeStr = $"{payloadSize} bytes";
            }
            else if (payloadSize < 1000000)
            { double x = (double)payloadSize / 1000; sizeStr = $"{Math.Round(x, 1)} KB";                                         
            }
            else 
            {
                double x = (double)payloadSize / 1000000; sizeStr = $"{Math.Round(x, 2)} MB";              

            }            
            lbSize.Text = sizeStr;
            lbDetails.Text = info.Details;          
            int remainingData = (W4ShareServer.Server.DataUsageQuota -  W4ShareServer.Server.DataUsageUntilNow)/1000000 - (int) estimation;
            
            lbEstimatedCost.Text = $"Chi phí: {estimation} MB | Còn lại: {remainingData} MB";

        }

        private void btGrantPermission_Click(object sender, EventArgs e)
        {
            string IPAddr = this.receiveInfo.IPAddress;
            try
            {
                string reply = "5:::1\0";
                Helper.SendMessageNoReply(IPAddr, W4ShareServer.Server.CurrentMembers[receiveInfo.IPAddress].ListenPort, reply);
                //W4ShareServer.Server.ReceiveInfos.Remove(receiveInfo.IPAddress);
                this.Enabled = false;
                W4ShareServer.Server.IsSubnetAvailable = false;

            }
            catch (Exception ex) { } //HANDLE MEMBER DISCONNECTED / SELF CONNECTION LOSS EXCEPTION

            string receiverIPAddr = "";
            string jsonStr = JsonSerializer.Serialize(receiveInfo);
            string receiveInfoMessage = $"6:::{jsonStr}\0";
            foreach (string receiverIp in this.receiveInfo.ReceiverAddresses)
            {
                try
                {
                    receiverIPAddr = receiverIp;
                    Helper.SendMessageNoReply
                        (receiverIp, W4ShareServer.Server.CurrentMembers[receiverIPAddr].ListenPort, receiveInfoMessage);
                }
                catch (Exception ex) { }///HANDLE CONNECTIVITY LOSS / MEMBER DISCONNECTED
            }


            string otherIpAddr = "";

            foreach (FileShareInfo info in W4ShareServer.Server.ReceiveInfos.Values)
            {
                try
                {
                    if (!info.IPAddress.Equals(IPAddr))
                    {
                        otherIpAddr = info.IPAddress;
                        string reply = "5:::0\0";
                        Helper.SendMessageNoReply(otherIpAddr, W4ShareServer.Server.CurrentMembers[otherIpAddr].ListenPort, reply);
                    }
                }
                // W4ShareServer.Server.ReceiveInfos.Clear();
                
            
            catch (Exception ex) { } //HANDLE MEMBER DISCONNECTED / SELF CONNECTION LOSS EXCEPTION, TOO
            finally { if (!info.IPAddress.Equals(IPAddr)) W4ShareServer.Server.ReceiveInfos.Remove(info.IPAddress); }
            }
            this.Parent.Controls.Clear();

        }

        private void btDeny_Click(object sender, EventArgs e)
        {
            string IPAddr = this.receiveInfo.IPAddress;
            try
            {
                string reply = "5:::0\0";
                Helper.SendMessageNoReply(IPAddr, W4ShareServer.Server.CurrentMembers[receiveInfo.IPAddress].ListenPort, reply);
                W4ShareServer.Server.ReceiveInfos.Remove(receiveInfo.IPAddress);
                this.Parent.Controls.Remove(this);
            }
            catch (Exception ex) {     }

        }
    }
}
