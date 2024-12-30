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
    public partial class OnGoingTaskUserControl : UserControl
    {
        public OnGoingTaskUserControl()
        {
            InitializeComponent();

            lbPartnerInfo.Text = "Đến: Lê Thị Thanh Thảo\nMemberID: 22523255";
            lbPercentage.Text = @"70%";
            lbFileInfo.Text = @"IT007-Chương3.pdf, DaiSoTuyenTinh.docx, My Document";
            progressBar1.Maximum = 100; progressBar1.Minimum = 0; progressBar1.Value = 70;
        }
        public OnGoingTaskUserControl(W4ShareTask task)
        {
            InitializeComponent();
            bool isSending = W4ShareSender.Sender.IsSending;
            this.Tag = task.PartnerInfo.IPAddress;

            string partnerInfoStr = isSending ? "Đến: " : "Từ: ";
            partnerInfoStr += task.PartnerInfo.FullName + "\n" + "MemberID: " + task.PartnerInfo.MemberID;
            lbPartnerInfo.Text = partnerInfoStr;

            if (task.Status.Equals("ongoing"))
            {
                int percentage = (int)(((long)task.ReceivedBytes * 100 / task.TotalSize));
                lbPercentage.Text = $"{percentage.ToString()}%";
                lbFileInfo.Text = task.Details.ToString();
                progressBar1.Maximum = 100; progressBar1.Minimum = 0; progressBar1.Value = percentage;
            }
            else if (task.Status.Equals("canceled"))
            { progressBar1.Hide(); lbPercentage.Hide(); lbStatus.Text = "Đã hủy"; btCancel.Hide(); }
            else if (task.Status.Equals("failure"))
            { progressBar1.Hide(); lbPercentage.Hide(); lbStatus.Text = "Không thành công"; btCancel.Hide(); }
            else if (task.Status.Equals("success"))
            { progressBar1.Hide(); lbPercentage.Hide(); lbStatus.Text = "Đã hoàn tất"; btCancel.Hide(); }

        }
        public void UpdateProgress(int progress)
        {
            Invoke(() =>
            {
                progressBar1.Value = progress; lbPercentage.Text = $"{progress.ToString()}%"; lbStatus.Text = "Đang truyền...";
                if (progress >= 100) { btCancel.Hide(); lbStatus.Text = "Đã hoàn tất";   }
            });
        }
        public void CancelTask()
        {
            TcpClient? client;
            if (W4ShareSender.Sender.IsSending) W4ShareSender.Sender.OnGoingTasks[(string)this.Tag].TcpClientRef.TryGetTarget(out client);
            else W4ShareReceiver.Receiver.OnGoingTasks[(string)this.Tag].TcpClientRef.TryGetTarget(out client);

            if (client != null) client.Close();
            
            else if (W4ShareSender.Sender.IsSending)
            {               
                    W4ShareSender.Sender.OnGoingTasks[(string)this.Tag].Status = "canceled";
                    if (W4ShareSender.AllTasksFinished()) W4ShareSender.FinishSending();                           
            }       // Receiver hasn't connected yet! Cannot be redirected to catch {} block, as that only deals with TcpClient
            
            Invoke(() => { progressBar1.Hide(); lbPercentage.Hide(); lbStatus.Text = "Đã hủy"; btCancel.Hide(); });
        }
        public void MarkAsFailure()
        {            
            Invoke(() => { progressBar1.Hide(); lbPercentage.Hide(); lbStatus.Text = "Không thành công"; btCancel.Hide(); });
        }
        private void btCancel_Click(object sender, EventArgs e)
        {
            CancelTask();
        }
    }
}
