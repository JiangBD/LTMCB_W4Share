using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace W4Share
{
    public partial class CurrentSubnetTaskUserControl : UserControl
    {
        private bool keepBlinking = true;
        public CurrentSubnetTaskUserControl()
        {
            InitializeComponent();
        }

        private void CurrentSubnetTaskUserControl_ParentChanged(object sender, EventArgs e)
        {
            if (this.Parent != null)
            {
                if (!W4ShareServer.Server.IsSubnetAvailable && W4ShareServer.Server.ReceiveInfos.Count == 1)
                {
                    FileShareInfo info = W4ShareServer.Server.ReceiveInfos.FirstOrDefault().Value;
                    string senderstr = $"Người gửi: {W4ShareServer.Server.CurrentMembers[info.IPAddress].FullName}" +
                        $" - {W4ShareServer.Server.CurrentMembers[info.IPAddress].MemberID}";
                    string receivers = "Người nhận:\n";
                    foreach (string recvIP in info.ReceiverAddresses)
                    {
                        receivers += $"{W4ShareServer.Server.CurrentMembers[recvIP].FullName}" +
                        $" - {W4ShareServer.Server.CurrentMembers[recvIP].MemberID}\n";
                    }
                    receivers = receivers.Substring(0, receivers.Length - 1);
                    string details = "Chi tiết: " + info.Details;
                    lbTaskInfo.Text = $"{senderstr}\n{receivers}\n{details}";
                    Task.Run(async () =>
                    {
                        while (true)
                        {
                            await Task.Delay(200);
                            this.Invoke(() => { lbHappening.Text = "";});
                            await Task.Delay(100);
                            this.Invoke(() => {lbHappening.Text = "Đang diễn ra..."; });
                            if (!keepBlinking) break;
                        }

                    });
                }

            }
            else { keepBlinking = false; Thread.Sleep(80); }
        }

        private void btCancel_Click(object sender, EventArgs e)
        {
            keepBlinking = false; Thread.Sleep(80);
            W4ShareServer.Server.ReceiveInfos.Clear(); //EMPTY NOW!!!
            var info = W4ShareServer.Server.ReceiveInfos.FirstOrDefault().Value;
            int estimatedcost = (int)(W4ShareServer.Server.Statistics.CostRate * info.TotalSize * info.ReceiverAddresses.Length); 
                
            W4ShareServer.Server.DataUsageUntilNow += estimatedcost;
            W4ShareServer.Server.IsSubnetAvailable = true;
        }
    }
}
