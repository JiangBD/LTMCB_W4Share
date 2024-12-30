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
    public partial class ChooseReceiversForm : Form
    {
        
        private List<W4ShareMemberInfo> CurrentMembers;
        public ChooseReceiversForm()
        {
            InitializeComponent();
            CurrentMembers = W4ShareStation.Station.CurrentPartnersDict.Values.ToList();
            foreach (W4ShareMemberInfo x in CurrentMembers)
                checkedListBox1.Items.Add(x.FullName + " - " + x.MemberID);
        }
        public ChooseReceiversForm(MainForm form)
        {
            
            InitializeComponent();            
        }

        private void btConfirm_Click(object sender, EventArgs e)
        {
            if (checkedListBox1.CheckedItems.Count > 0)
            {
                List<string> pickedAddresses = new();
                foreach (int i in checkedListBox1.CheckedIndices)
                {
                    pickedAddresses.Add(CurrentMembers[i].IPAddress);
                }
                W4ShareSender.Sender.SendInfo.ReceiverAddresses = pickedAddresses.ToArray();

                this.Close();
            }
        }
        private void ChooseReceiversForm_FormClosed(object sender, FormClosedEventArgs e)
        {            
            {
                if (W4ShareSender.Sender.SendInfo.ReceiverAddresses == null)
                {
                    W4ShareSender.Sender.SendInfo.ReceiverAddresses = [""];
                }
                
             //   W4ShareSender.Sender.Counter.Signal();
            }

        }

        private void ChooseReceiversForm_VisibleChanged(object sender, EventArgs e)        {   }
    }
}
