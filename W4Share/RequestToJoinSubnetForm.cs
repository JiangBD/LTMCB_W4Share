using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace W4Share
{
    public partial class RequestToJoinSubnetForm : Form
    {
        public RequestToJoinSubnetForm()
        {
            InitializeComponent();
        }
        private string? CheckAndParseIPAddress()
        {
            string ipaddr = null;
            try
            {
                int octet1 = int.Parse(tbNumber1.Text);
                int octet2 = int.Parse(tbNumber2.Text);
                int octet3 = int.Parse(tbNumber3.Text);
                int octet4 = int.Parse(tbNumber4.Text);
                if (octet1 > 255 || octet1 < 1 || octet2 > 255 || octet2 < 1 || octet3 > 255 || octet3 < 1 || octet4 > 255 || octet4 < 1)
                    throw new Exception();
                ipaddr = $"{tbNumber1.Text}.{tbNumber2.Text}.{tbNumber3.Text}.{tbNumber4.Text}";
            }
            catch (Exception ex) { }
            return ipaddr;
        }

        private void btRequest_Click(object sender, EventArgs e)
        {   string? IPAddr = CheckAndParseIPAddress();
            int port = -1;
            try { port = int.Parse(tbPort.Text); } catch (Exception ex) { }
           if (!string.IsNullOrEmpty(Helper.GetWifiIPv4Address()) && W4ShareStation.Station.ThisDevice.IsValidMemberInfo()
                && port > 60000 && !string.IsNullOrEmpty(IPAddr))
            { string jsonThisDevice = JsonSerializer.Serialize(W4ShareStation.Station.ThisDevice);
                try
                {   
                    Helper.SendMessageNoReply(IPAddr, port, $"1:::{jsonThisDevice}\0");
                    W4ShareStation.Station.ServerInfo.IPAddress = IPAddr;
                    W4ShareStation.Station.ServerInfo.ListenPort = port;
                    W4ShareStation.Station.ServerInfo.IPAddress = IPAddr.ToString();
                    W4ShareStation.Station.ServerInfo.ListenPort = port;


                    MessageBox.Show("Đã gửi yêu cầu tham gia tới server...");
                    this.Close();
                }
                catch ( Exception ex ) { MessageBox.Show("Không thể kết nối tới server đã nhập!"); }
            }
           else
           {
                if (string.IsNullOrEmpty(Helper.GetWifiIPv4Address())) { Helper.HandleConnectivityLoss(); return; }
                MessageBox.Show("Vui lòng kiểm tra lại thông tin của thiết bị này,\nhoặc thông tin về server."); 
           }
        }
    }
}
