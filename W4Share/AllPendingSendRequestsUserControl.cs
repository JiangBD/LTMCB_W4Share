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
    public partial class AllPendingSendRequestsUserControl : UserControl , IUpdatable
    {
        public AllPendingSendRequestsUserControl()
        {
            InitializeComponent();

        }
        private void LoadSendRequests()
        {
            panel1.Controls.Clear();
            if (W4ShareServer.Server.IsSubnetAvailable)
            {
                List<FileShareInfo> SendRequests = W4ShareServer.Server.ReceiveInfos.Values.ToList();
                for (int i = W4ShareServer.Server.ReceiveInfos.Count - 1; i >= 0; i--)
                {
                    PendingSendRequestUserControl uc = new PendingSendRequestUserControl(SendRequests[i]);
                    panel1.Controls.Add(uc);
                    uc.Dock = DockStyle.Top;
                }
            }
        }

        private void AllPendingSendRequestsUserControl_ParentChanged(object sender, EventArgs e)
        {   if (this.Parent != null )
            LoadSendRequests();
        }
        public void UpdateDisplay(string instruction)
        {
            string[] fields = instruction.Split(":::");
            if (fields[0].Equals("newsendrequest")) LoadSendRequests();
        }

        public void ShowDialog(string instruction) { }

    }
}
