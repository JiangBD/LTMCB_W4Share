using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace W4Share
{
    public partial class HistoriesUserControl : UserControl, IUpdatable
    {
        public HistoriesUserControl()
        {
            InitializeComponent();
        }
        private void LoadReceiveHistories()
        {
            lvReceive.Items.Clear();
            List<History> receiveHistoriesList = new List<History>();
            List<History> allHistoriesList = W4ShareStation.Station.Histories;
            for (int i = allHistoriesList.Count - 1; i >= 0; i--)
            { if (allHistoriesList[i].Send == 0) receiveHistoriesList.Add(allHistoriesList[i]); }
            foreach (History history in receiveHistoriesList)
            {
                Invoke(() =>
                {
                    ListViewItem item = new ListViewItem(history.PartnerId);
                    item.SubItems.Add(history.Time); item.SubItems.Add(history.Details); item.SubItems.Add(history.Directory);
                    lvReceive.Items.Add(item);
                });
            }
        }
        private void LoadSendHistories()
        {
            lvSend.Items.Clear();
            List<History> sendHistoriesList = new List<History>();
            List<History> allHistoriesList = W4ShareStation.Station.Histories;
            for (int i = allHistoriesList.Count - 1; i >= 0; i--)
            { if (allHistoriesList[i].Send == 1) sendHistoriesList.Add(allHistoriesList[i]); }
            foreach (History history in sendHistoriesList)
            {
                Invoke(() =>
                {
                    ListViewItem item = new ListViewItem(history.PartnerId);
                    item.SubItems.Add(history.Time); item.SubItems.Add(history.Details);
                    lvSend.Items.Add(item);
                });
            }
        }
        private void LoadAllPartners()
        {
            lvAllPartners.Items.Clear();
            List<W4ShareMemberInfo> allPartnersList = W4ShareStation.Station.AllPartnersDict.Values.ToList();
            
            for(int i = allPartnersList.Count -1; i >= 0; i--)            
            {
                Invoke(() =>
                {
                    ListViewItem item = new ListViewItem(allPartnersList[i].MemberID);
                    item.SubItems.Add(allPartnersList[i].FullName); item.SubItems.Add(allPartnersList[i].Details);
                    lvAllPartners.Items.Add(item);
                });
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 0)
            {
                LoadReceiveHistories();
            }
            else if (tabControl1.SelectedIndex == 1)
            { LoadSendHistories(); }
            else if (tabControl1.SelectedIndex == 2) { LoadAllPartners(); }


        }

        private void lvReceive_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lvReceive.Items.Count > 0)
            {
                ListViewItem selectedItem = lvReceive.SelectedItems[0];
                string folderPath = selectedItem.SubItems[3].Text;
                if (Directory.Exists(folderPath)) Helper.OpenFolderInExplorer(folderPath);
            }
        }
        public void UpdateDisplay(string instruction)
        { }
        public void ShowDialog(string instruction) { }

        private void HistoriesUserControl_ParentChanged(object sender, EventArgs e)
        {   if (this.Parent != null)
            {
                LoadReceiveHistories();
            }

        }
    }
}
