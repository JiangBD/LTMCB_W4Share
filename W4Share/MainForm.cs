using System.Runtime.InteropServices;


namespace W4Share
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            toolTip1.SetToolTip(btStationInfo, "Thông tin chung về thiết bị của bạn");
            toolTip1.SetToolTip(btSendFiles, "Chọn file/folder để chia sẻ");
        }


        private void pnServerContent_Resize(object sender, EventArgs e) { }
        private void ShowNoConnectionUserControl()
        {
            var uc = new BlankMutiPurposeUserControl("Bạn hiện không có kết nối mạng.");
            pnStationContent.Controls.Clear();
            pnStationContent.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
        }

        private void btStationInfo_Click(object sender, EventArgs e)
        {
            //Helper.HandleConnectivityLoss();

            if (!string.IsNullOrEmpty(Helper.GetWifiIPv4Address()))
                ShowStationInfoScreen();
            else
            {
                Helper.HandleConnectivityLoss();
                ShowNoConnectionUserControl();
            }
        }


        private async void btSendFiles_Click(object sender, EventArgs e)
        {            
            if (W4ShareReceiver.Receiver.IsReceiving)
            {
                BlankMutiPurposeUserControl nouc = new BlankMutiPurposeUserControl
                    ("    Bạn đang nhận file.    \n(xem cụ thể tại mục Đang Diễn Ra)");
                pnStationContent.Controls.Clear();
                pnStationContent.Controls.Add((nouc));
                nouc.Dock = DockStyle.Fill;
                return;
            }

            if (W4ShareSender.Sender.IsSending)
            {
                BlankMutiPurposeUserControl nouc = new BlankMutiPurposeUserControl
                    ("    Bạn đang gửi file.   \n(xem cụ thể tại mục Đang Diễn Ra)");
                pnStationContent.Controls.Clear();
                pnStationContent.Controls.Add((nouc));
                nouc.Dock = DockStyle.Fill;
                return;
            }


            if (W4ShareSender.Sender.IsZipping)
            {
                var uc = new ZippingUserControl();
                pnStationContent.Controls.Clear();
                pnStationContent.Controls.Add((uc));
                uc.Dock = DockStyle.Fill;
                ContentAreaTracker.StationContentArea = uc;
                return;
            }
            if (W4ShareSender.Sender.IsWaitingForSendPermission)
            {
                BlankMutiPurposeUserControl nouc = new BlankMutiPurposeUserControl
                    ("Bạn có 1 yêu cầu gửi file\nđang được server xem xét.");
                pnStationContent.Controls.Clear();
                pnStationContent.Controls.Add((nouc));
                nouc.Dock = DockStyle.Fill;
                return;
            }
            if (!string.IsNullOrEmpty(Helper.GetWifiIPv4Address()))
            {
                if (!W4ShareStation.Station.HasServer)
                {
                    BlankMutiPurposeUserControl nouc = new BlankMutiPurposeUserControl("Bạn hiện chưa có server mạng nhóm.\nTham gia mạng nhóm để bắt đầu chia sẻ dữ liệu");
                    pnStationContent.Controls.Clear();
                    pnStationContent.Controls.Add((nouc));
                    nouc.Dock = DockStyle.Fill;
                    return;
                }

                bool available = false;
                try
                {
                    string serverReply = await Helper.SendMessageWithReply
                         (W4ShareStation.Station.ServerInfo.IPAddress, W4ShareStation.Station.ServerInfo.ListenPort, "2\0");
                    Thread.Sleep(330);
                    available = serverReply[0] == '1';

                }
                catch (Exception ex)
                {
                    if (!Helper.IsValidListener(W4ShareStation.Station.ServerInfo.IPAddress, W4ShareStation.Station.ServerInfo.ListenPort))
                        Helper.HandleUnreachableServer();

                }
                if (!available)
                {
                    lbTitle.Text = "Mạng Nhóm Đang Bận";
                    pnStationContent.Controls.Clear();
                    UnavailableSubnetUserControl y = new();
                    y.Dock = DockStyle.Fill;
                    pnStationContent.Controls.Add(y);
                    ContentAreaTracker.StationContentArea = y;
                    return;
                }


                lbTitle.Text = "Chọn File Để Gửi";
                pnStationContent.Controls.Clear();
                DragDrogFilesUserControl x = new DragDrogFilesUserControl();
                x.Dock = DockStyle.Fill;
                pnStationContent.Controls.Add(x);
                ContentAreaTracker.StationContentArea = x;
            }
            else
            {
                ShowNoConnectionUserControl();
                Helper.HandleConnectivityLoss();
            }
        }

        private void btCurrentTasks_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Helper.GetWifiIPv4Address()))
            {
                lbTitle.Text = "Các Công Việc Đang Diễn Ra";
                pnStationContent.Controls.Clear();
                AllOnGoingTasksUserControl x = new AllOnGoingTasksUserControl();
                pnStationContent.Controls.Add(x);
                x.Dock = DockStyle.Fill;
                ContentAreaTracker.StationContentArea = x;
            }
            else
            {
                ShowNoConnectionUserControl();
                Helper.HandleConnectivityLoss();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

            AllocConsole();
            InitializeConsole();
            if (!string.IsNullOrEmpty(Helper.GetWifiIPv4Address()))
            {
                ShowStationInfoScreen();
                tpServer.Controls.Add(new PromoteServerUserControl() { Dock = DockStyle.Fill });
              //  ContentAreaTracker.MainFormRef = new WeakReference<MainForm>(this);
            }
            else
            {
                Helper.HandleConnectivityLoss();
                ShowNoConnectionUserControl();
            }
        }
        private void ShowStationInfoScreen()
        {
            pnStationContent.Controls.Clear();
            lbTitle.Text = "Thông Tin Thành Viên";
            StationInfoUserControl stationInfoUserControl = new StationInfoUserControl();
            stationInfoUserControl.Dock = DockStyle.Fill;
            pnStationContent.Controls.Add(stationInfoUserControl);
            ContentAreaTracker.StationContentArea = stationInfoUserControl;

        }
        private void ShowPendingFileScreen()
        {
            pnStationContent.Controls.Clear();
            lbTitle.Text = "File Đang Chờ";
            var info = W4ShareReceiver.Receiver.ReceiveInfo;
            
                if (info != null )
                {
                    
                    PendingFileUserControl uc = new PendingFileUserControl();
                    uc.Dock = DockStyle.Top;
                    pnStationContent.Controls.Add(uc);
                    ContentAreaTracker.StationContentArea = uc;                
                }               
            
        }
        private void InitializeConsole()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
        }
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool AllocConsole();

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 0)
            {
                if (Helper.GetWifiIPv4Address() == null)
                {
                    Helper.HandleConnectivityLoss();
                    ShowNoConnectionUserControl();
                    return;
                }
                ShowStationInfoScreen();
            }
            else // == 1
            {
                tpServer.Controls.Clear();
                if (Helper.GetWifiIPv4Address() == null)
                {
                    Helper.HandleConnectivityLoss();
                    var uc = new BlankMutiPurposeUserControl("Bạn hiện không có kết nối mạng.");
                    tpServer.Controls.Add(uc);
                    uc.Dock = DockStyle.Fill; 
                    return;                    
                }
                if (W4ShareStation.Station.IsServer)
                {
                    var mainServerUC = new MainServerUserControl();
                    tpServer.Controls.Add(mainServerUC);
                    mainServerUC.Dock = DockStyle.Fill;
                    return;
                }
                if (!W4ShareStation.Station.IsServer && W4ShareStation.Station.HasServer)
                {
                    var uc = new BlankMutiPurposeUserControl("Thiết bị này đã có server mạng nhóm.");
                    tpServer.Controls.Add(uc);
                    uc.Dock = DockStyle.Fill;
                    return;
                }
                if (!W4ShareStation.Station.IsServer && !W4ShareStation.Station.HasServer)
                {
                    var uc = new PromoteServerUserControl();
                    tpServer.Controls.Add(uc);
                    uc.Dock = DockStyle.Fill;
                    return;
                }
            }

        }

        private void btPendingFiles_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Helper.GetWifiIPv4Address()))
                 ShowPendingFileScreen();
            else if (Helper.GetWifiIPv4Address() == null)
            {
                Helper.HandleConnectivityLoss();
                ShowNoConnectionUserControl();
            }
            else
            {


            }
        }

        private void btHistory_Click(object sender, EventArgs e)
        {
            pnStationContent.Controls.Clear();
            lbTitle.Text = "Lịch Sử";

            HistoriesUserControl uc = new HistoriesUserControl();
            uc.Dock = DockStyle.Fill;
            pnStationContent.Controls.Add(uc);
            ContentAreaTracker.StationContentArea = uc;

        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {   string IPAddr = W4ShareStation.Station.ServerInfo.IPAddress;
            int port = W4ShareStation.Station.ServerInfo.ListenPort;
            if (Helper.GetWifiIPv4Address() != null && Helper.IsValidListener(IPAddr,port) && !W4ShareStation.Station.IsServer)
                Helper.SendMessageNoReply(IPAddr,port,$"4:::{W4ShareStation.Station.ThisDevice.IPAddress}\0");


        }
        /*        public void ShowChooseReceiversDialogForm()
{
  Invoke(() => {
      this.Enabled = false;
       ContentAreaTracker.ChooseReceiversForm.Show();

  });
}*/
    }
}
