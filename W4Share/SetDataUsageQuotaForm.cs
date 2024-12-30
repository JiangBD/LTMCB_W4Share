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
    public partial class SetDataUsageQuotaForm : Form
    {   
        DataUsageUserControl userControl;
        public SetDataUsageQuotaForm()
        {
            InitializeComponent();

        }
        public SetDataUsageQuotaForm(int value, DataUsageUserControl userControl)
        {
            InitializeComponent();
            numericUpDown1.Value = value;
            this.userControl = userControl;
        }

        private void btSetQuota_Click(object sender, EventArgs e)
        {
            int quota = (int)(numericUpDown1.Value);
            if (quota * 1000000 > W4ShareServer.Server.DataUsageQuota)
            {
                W4ShareServer.Server.DataUsageQuota = quota * 1000000;
                Thread.Sleep(80);
                if (userControl != null) userControl.ShowStatistics();
                this.Close();
            }
            else MessageBox.Show("Giới hạn lưu lượng mới phải lớn hơn giới hạn lưu lượng cũ!");
        }
    }
}
