using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace W4Share
{
    public partial class SubnetStatusUserControl : UserControl, IUpdatable
    {
        public SubnetStatusUserControl()
        {
            InitializeComponent();
            DisplaySubnetInfo();
        }
        private void DisplaySubnetInfo()
        {   //MemberID: 22520333\nHọ và tên: trương thị nguyệt Thu\nIP: 192.168.221.17\nPort:60001                
                W4ShareMemberInfo thisdevice = W4ShareStation.Station.ThisDevice;
            while (W4ShareServer.Server.TCPListener == null) { }
                int serverPort = ((IPEndPoint)W4ShareServer.Server.TCPListener.LocalEndpoint).Port;
                string serverInfo = $"MemberID: {thisdevice.MemberID}\nHọ và tên: {thisdevice.FullName}" +
                    $"\nIP: {thisdevice.IPAddress}\nPort: {serverPort}";
                lbServerInfo.Text = serverInfo;


                pnCurrentSubnetMembers.Controls.Clear();
                var currentMembersList = W4ShareServer.Server.CurrentMembers.Values.ToList();
                for (int i = currentMembersList.Count - 1; i >= 0; i--)
                {   W4ShareMemberInfo currentMember = currentMembersList[i];
                    SubnetMemberUserControl uc = new SubnetMemberUserControl(currentMember);
                    pnCurrentSubnetMembers.Controls.Add(uc);
                    uc.Dock = DockStyle.Top;
                    uc.HideButtons();
                }
        }
        public void UpdateDisplay(string instruction)
        { }

        public void ShowDialog(string instruction)
        {

        }
    }
}
