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
    public partial class MainServerUserControl : UserControl, IUpdatable
    {
        public MainServerUserControl()
        {
            InitializeComponent();
            ShowSubnetStatusScreen();
            /*            var y = new SubnetMemberUserControl();
                        y.SetText("MemberID: 22520333 \n Họ và tên: trương thị nguyệt Thu\nIP: 192.168.221.17\nPort:60001");            
                        ;*/
        }
        private void MainServerUserControl_Resize(object sender, EventArgs e) { }
        private void ShowSubnetStatusScreen()
        {
            pnMainContent.Controls.Clear();
            if (!string.IsNullOrEmpty(Helper.GetWifiIPv4Address()))
            {
                lbTitle.Text = "Trạng Thái Mạng Nhóm";
                var uc = new SubnetStatusUserControl();
                pnMainContent.Controls.Add(uc);
                uc.Dock = DockStyle.Fill;
                ContentAreaTracker.ServerContentArea = uc;
            }
            else
            {
                lbTitle.Text = "Đã xảy ra lỗi!";
                var uc = new BlankMutiPurposeUserControl("Bạn hiện không có kết nối mạng");
                pnMainContent.Controls.Add(uc);
                uc.Dock = DockStyle.Fill;
                ContentAreaTracker.ServerContentArea = uc;
                Helper.HandleConnectivityLoss();
            }

        }
        private void ShowAllPendingMembersScreen()
        {
            pnMainContent.Controls.Clear();
            if (!string.IsNullOrEmpty(Helper.GetWifiIPv4Address()))
            {
                lbTitle.Text = "Thành Viên Đang Chờ";
                var uc = new AllPendingMembersUserControl();
                pnMainContent.Controls.Add(uc);
                uc.Dock = DockStyle.Fill;
                ContentAreaTracker.ServerContentArea = uc;

            }
            else
            {
                lbTitle.Text = "Đã xảy ra lỗi!";
                var uc = new BlankMutiPurposeUserControl("Bạn hiện không có kết nối mạng");
                pnMainContent.Controls.Add(uc);
                uc.Dock = DockStyle.Fill;
                ContentAreaTracker.ServerContentArea = uc;
                Helper.HandleConnectivityLoss();
            }
        }
        private void ShowAllPendingSendRequestsScreen()
        {
            pnMainContent.Controls.Clear();
            if (!string.IsNullOrEmpty(Helper.GetWifiIPv4Address()))
            {
                lbTitle.Text = "Các Yêu Cầu Gửi File";
                var uc = new AllPendingSendRequestsUserControl();
                pnMainContent.Controls.Add(uc);
                uc.Dock = DockStyle.Fill;
                ContentAreaTracker.ServerContentArea = uc;
            }
            else
            {
                lbTitle.Text = "Đã xảy ra lỗi!";
                var uc = new BlankMutiPurposeUserControl("Bạn hiện không có kết nối mạng");
                pnMainContent.Controls.Add(uc);
                uc.Dock = DockStyle.Fill;
                ContentAreaTracker.ServerContentArea = uc;
                Helper.HandleConnectivityLoss();
            }

        }
        private void ShowDataQuotaScreen()
        {
            pnMainContent.Controls.Clear();
            if (!string.IsNullOrEmpty(Helper.GetWifiIPv4Address()))
            {
                lbTitle.Text = "Các Yêu Cầu Gửi File";
                var uc = new DataUsageUserControl();
                pnMainContent.Controls.Add(uc);
                uc.Dock = DockStyle.Fill;
                ContentAreaTracker.ServerContentArea = uc;
            }
            else
            {
                lbTitle.Text = "Đã xảy ra lỗi!";
                var uc = new BlankMutiPurposeUserControl("Bạn hiện không có kết nối mạng");
                pnMainContent.Controls.Add(uc);
                uc.Dock = DockStyle.Fill;
                ContentAreaTracker.ServerContentArea = uc;
                Helper.HandleConnectivityLoss();
            }

        }


        private void btSubnetStatus_Click(object sender, EventArgs e)
        { ShowSubnetStatusScreen(); }

        private void btPendingMembers_Click(object sender, EventArgs e)
        { ShowAllPendingMembersScreen(); }

        public void UpdateDisplay(string instruction) { }
        public void ShowDialog(string instruction) { }

        private void btPendingSendRequests_Click(object sender, EventArgs e)
        {
            ShowAllPendingSendRequestsScreen();
        }

        private void btTrafficTracking_Click(object sender, EventArgs e)
        {
            ShowDataQuotaScreen();
        }

        private void btOnGoingTasks_Click(object sender, EventArgs e)
        {
            pnMainContent.Controls.Clear();        

            if (!string.IsNullOrEmpty(Helper.GetWifiIPv4Address()))
            {
                lbTitle.Text = "Hoạt Động Đang Diễn Ra Trong Mạng Nhóm";
                if (!W4ShareServer.Server.IsSubnetAvailable && W4ShareServer.Server.ReceiveInfos.Count == 1)
                {                
                    var uc = new CurrentSubnetTaskUserControl();
                pnMainContent.Controls.Add(uc);
                    uc.Dock = DockStyle.Top;
                    ContentAreaTracker.ServerContentArea = null;
                }
            }
            else
            {
                lbTitle.Text = "Đã xảy ra lỗi!";
                var uc = new BlankMutiPurposeUserControl("Bạn hiện không có kết nối mạng");
                pnMainContent.Controls.Add(uc);
                uc.Dock = DockStyle.Fill;
                ContentAreaTracker.ServerContentArea = uc;
                Helper.HandleConnectivityLoss();
            }
        }
    }
}
