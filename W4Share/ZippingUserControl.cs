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
    public partial class ZippingUserControl : UserControl, IUpdatable
    {
        public ZippingUserControl()
        {
            InitializeComponent();
                        
                label1.Text = "Đang xử lí... ";
            
        }

        private void pictureBox2_Click(object sender, EventArgs e) {   }

        public void UpdateDisplay(string instruction)
        {
            string[] fields = instruction.Split(":::");
            if (fields[0].Equals("zippingprogress"))
            {
                int progress = int.Parse(fields[1]);
                if (W4ShareSender.Sender.SendInfo.ZipFilePath == null)
                    Invoke(() => { W4ShareSender.Sender.SendInfo.ZippingProgress = progress; pBar.Value = progress; });
                else Invoke(() =>  pBar.Hide());
            }       
            

        }

        public void ShowDialog(string instruction)
        {
            string[] fields = instruction.Split(":::");
            if (fields[0].Equals("choosereceivers"))
            {
                ManualResetEvent resetEvent = new(false);


               // Thread newThread = new Thread(() =>
               Invoke( () =>  
                {
                    try
                    {
                        ChooseReceiversForm dialogForm = new();
                        dialogForm.ShowDialog();
                    }
                    finally
                    {
                        resetEvent.Set(); // Signal that the dialog has closed
                    }
                });
                // Set the thread to STA (required for UI threads)
                /*newThread.SetApartmentState(ApartmentState.STA);
                // Start the thread
                newThread.Start();*/
                resetEvent.WaitOne();
                return;
            }
            if (fields[0].Equals("hitssizelimit"))
            {
                Invoke(() =>
                {
                    MessageBox.Show("Dữ liệu muốn gửi đi vượt quá kích thước tối đa cho phép (120 MB)\nYêu cầu gửi bị hủy!");
                });
                return;
            }
            if (fields[0].Equals("hitssizelimit2"))
            {
                Invoke(() =>
                {
                    MessageBox.Show("Chuẩn bị dữ liệu không thành công.\nYêu cầu gửi bị hủy!");
                });
                return;
            }
            if (fields[0].Equals("senddenied"))
            {
                Invoke(() =>
                {
                    MessageBox.Show("Yêu cầu gửi file của bạn đã bị server từ chối!");
                });
                return;
            }
        }
    }
}
