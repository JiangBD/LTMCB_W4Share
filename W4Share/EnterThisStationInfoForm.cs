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
    public partial class EnterThisStationInfoForm : Form
    { W4ShareMemberInfo ThisDeviceInfo;
        public EnterThisStationInfoForm()
        {
            InitializeComponent();
            var thisdevice = W4ShareStation.Station.ThisDevice; 
            if (!string.IsNullOrEmpty( thisdevice.MemberID) )
            {
                tbMemberID.Text = thisdevice.MemberID;
                tbFullName.Text = thisdevice.FullName;
                tbDetails.Text = thisdevice.Details;
            }
            tt.SetToolTip(tbMemberID, "Có thể dùng MSSV, CCCD, GPLX,v.v");
        }
        private void btSaveInfo_Click(object sender, EventArgs e)
        { string IPAddr = W4ShareStation.Station.ThisDevice.IPAddress; 
            int port = W4ShareStation.Station.ThisDevice.ListenPort;
            this.ThisDeviceInfo = new()
            {
                MemberID = tbMemberID.Text,
                FullName = tbFullName.Text,
                Details = tbDetails.Text,
                IPAddress = !string.IsNullOrEmpty(IPAddr) ? IPAddr : "Không có",
                ListenPort = (port != null) ? port : -1
            };
            InitializeComponent();
            
            DatabaseAccessor.DeleteThisDevice();
            Thread.Sleep(90);
            DatabaseAccessor.InsertThisDevice(ThisDeviceInfo);
            W4ShareStation.Station.ThisDevice = ThisDeviceInfo;
            ContentAreaTracker.StationContentArea.UpdateDisplay("thisdeviceinfoupdated");
            this.Close();
        }
    }
}
