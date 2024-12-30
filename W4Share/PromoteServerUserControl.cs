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
    public partial class PromoteServerUserControl : UserControl
    {
        public PromoteServerUserControl()
        {
            InitializeComponent();

            label1.Text = "Đăng kí với server của mạng nhóm\n       hoặc";

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Helper.GetWifiIPv4Address() != null)
            {
                W4ShareServer.Start();
                TabPage? parent = (TabPage)this.Parent;
                parent.Controls.Clear();
                MainServerUserControl serverUC = new MainServerUserControl();
                serverUC.Dock = DockStyle.Fill;
                parent.Controls.Add(serverUC);

                W4ShareStation.Station.IsServer = true;
                W4ShareStation.Station.HasServer = true;
                while (W4ShareServer.Server.DataUsageQuota <= 0)(new SetDataUsageQuotaForm()).ShowDialog();
            }
            else MessageBox.Show("Không thể đặt máy này làm server.\nVui lòng kiểm tra kết nối mạng.");
        }
    }
}
