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
    public partial class AllPendingMembersUserControl : UserControl, IUpdatable
    {
        public AllPendingMembersUserControl()
        {
            InitializeComponent();
            Thread.Sleep(100);
            
        }

        private void LoadPendingMembers()
        {
            Invoke(() =>
        {
            panel1.Controls.Clear();
            foreach (W4ShareMemberInfo pendingMember in W4ShareServer.Server.PendingMembers.Values)
            {                
                SubnetMemberUserControl uc = new SubnetMemberUserControl(pendingMember);
                panel1.Controls.Add(uc);
                uc.Dock = DockStyle.Top;
            }
        });

        }
        public void UpdateDisplay(string instruction)
        {
            string[] fields = instruction.Split(":::");
            if (fields[0].Equals("newpendingmember")) LoadPendingMembers();

        }

        public void ShowDialog(string instruction) { }

        private void AllPendingMembersUserControl_ParentChanged(object sender, EventArgs e)
        {
            if (Parent != null)
            {
                LoadPendingMembers();
            }




        }
    }
}
