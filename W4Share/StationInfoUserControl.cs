
namespace W4Share
{
    public partial class StationInfoUserControl : UserControl, IUpdatable
    {
        public StationInfoUserControl()
        {
            InitializeComponent();

        }
        private void DisplayThisDeviceInfo()
        {
            if (W4ShareStation.Station.ThisDevice.MemberID != null)
            {
                W4ShareMemberInfo thisDevice = W4ShareStation.Station.ThisDevice;
                string MemberID = thisDevice.MemberID != null ? thisDevice.MemberID : "Chưa có";
                string FullName = thisDevice.FullName != null ? thisDevice.FullName : "Chưa có";
                string ipaddr = thisDevice.IPAddress != null ? thisDevice.IPAddress : "Chưa có";
                string portStr = thisDevice.ListenPort != null ? thisDevice.ListenPort.ToString() : "Chưa có";
                string details = thisDevice.Details != null ? thisDevice.Details : "Chưa có";
                if (details.Length > 20) details = details.Insert(details.Length / 2, "\n");
                label1.Text = $"MemberID: {MemberID} " +
                    $"\nHọ và tên: {FullName}\nThông tin thêm: {details}\nIP: {ipaddr}\nPort: {portStr}";

            }
            else
            {
                label1.Text = "BẠN CẦN NHẬP THÔNG TIN\nGIỚI THIỆU BẢN THÂN...";
            }
            /*label1.Text = "MemberID: 23520525 \nHọ và tên: Trần Thị Nguyệt Thu\nThông tin thêm: Khoa CNPM2023, lớp CNPM2023.2 \nIP: 192.168.218.17\nPort: 59455";
            */
        }
        private void DisplaySubnetInfo()
        {
            if (W4ShareStation.Station.HasServer)
            {   while (W4ShareStation.Station.ServerInfo == null) { }
                W4ShareMemberInfo serverinfo = W4ShareStation.Station.ServerInfo;
                string serverinfoStr = $"ServerID: {serverinfo.MemberID} " +
                    $"\nHọ và tên: {serverinfo.FullName}\nThông tin thêm: {serverinfo.Details.Insert(serverinfo.Details.Length / 2, "\n")}" +
                    $"\nIP: {serverinfo.IPAddress}\nPort: {serverinfo.ListenPort}";
                Invoke(() =>
                {
                    label2.Text = serverinfoStr;
                    var memberList = W4ShareStation.Station.CurrentPartnersDict.Values.ToList();
                    if (memberList.Count > 0)
                    {
                        panel1.Show();
                        panel1.Controls.Clear();                        
                        btJoinSubnet.Hide();

                        for (int i = memberList.Count - 1; i >= 0; i--)
                        {
                            SubnetMemberUserControl uc = new SubnetMemberUserControl(memberList[i]);
                            uc.HideButtons();
                            panel1.Controls.Add(uc);
                            uc.Dock = DockStyle.Top;
                        }
                    }
                });
            }
        }

        private void btEdit_Click(object sender, EventArgs e)
        {
            (new EnterThisStationInfoForm()).ShowDialog();
        }

        private void btJoinSubnet_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrEmpty(Helper.GetWifiIPv4Address())
                && W4ShareStation.Station.ThisDevice.IsValidMemberInfo())
                (new RequestToJoinSubnetForm()).ShowDialog();
            else MessageBox.Show("Thiết bị không có kết nối mạng!");
        }
        public void UpdateDisplay(string instruction)
        {
            string[] fields = instruction.Split(":::");
            if (fields[0].Equals("thisdeviceinfoupdated"))
            {
                DisplayThisDeviceInfo();
                return;
            }
            if (fields[0].Equals("joingranted"))
            {
                DisplaySubnetInfo();
                return;
            }
            
        }


        public void ShowDialog(string instruction)
        {
            string[] fields = instruction.Split(":::");
            Invoke(() =>
            {
                if (fields[0].Equals("joingranted"))
                { MessageBox.Show("Yêu cầu tham gia mạng nhóm của bạn đã được chấp nhận."); }
                if (fields[0].Equals("joindenied"))
                { MessageBox.Show("Yêu cầu tham gia mạng nhóm của bạn đã bị từ chối!"); }

            });

            if (fields[0].Equals("choosereceivers"))
            {
                new ChooseReceiversForm().ShowDialog();  //  Invoke(() => ();
                return;
            }
            if (fields[0].Equals("hitssizelimit"))
            {
                Invoke ( () =>
                {
                    MessageBox.Show("Dữ liệu muốn gửi đi vượt quá kích thước tối đa cho phép (120 MB)\nYêu cầu gửi bị hủy!");
                } );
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

        private void StationInfoUserControl_Load(object sender, EventArgs e)    { }
        private void StationInfoUserControl_ParentChanged(object sender, EventArgs e)
        {   if (this.Parent != null)
            {
                DisplayThisDeviceInfo();
                DisplaySubnetInfo();
            }
        }
    }
}
