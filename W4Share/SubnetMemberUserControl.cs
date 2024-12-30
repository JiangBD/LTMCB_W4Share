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
    public partial class SubnetMemberUserControl : UserControl
    {
        private W4ShareMemberInfo memberInfo;
        public SubnetMemberUserControl()
        {
            InitializeComponent();
        }
        public SubnetMemberUserControl(W4ShareMemberInfo m)
        {//MemberID: 22520333\nHọ và tên: trương thị nguyệt Thu\nIP: 192.168.221.17\nPort:60001
            InitializeComponent();
            this.memberInfo = m;
            string memberDetails = memberInfo.Details.Length < 20 ? memberInfo.Details : memberInfo.Details.Insert(10,"\n");
            label1.Text = $"MemberID: {memberInfo.MemberID}\nHọ và tên: {memberInfo.FullName}\nChi tiết: {memberInfo.Details}" +
                $"\nIP: {memberInfo.IPAddress}\nPort: {memberInfo.ListenPort}";
        }
        
        public void SetText(string text)
        {
            // label2.Hide();
            label1.Text = text;
        }
        private void btRejectMember_Click(object sender, EventArgs e)
        {            
            Panel panel = (Panel)this.Parent;
            panel.Controls.Remove(this);
            try { Helper.SendMessageNoReply(memberInfo.IPAddress, memberInfo.ListenPort, "1:::0\0"); }
            catch (Exception ex) { }
            finally { W4ShareServer.Server.PendingMembers.Remove(this.memberInfo.IPAddress); }
        }
        public void HideButtons()
        { btAcceptMember.Hide();  btRejectMember.Hide(); }
        private void btAcceptMember_Click(object sender, EventArgs e)
        {
            Panel panel = (Panel)this.Parent;
            try 
            {
                W4ShareServer.AddNewSubnetMember(this.memberInfo);         
            }
            catch (Exception ex) { Console.WriteLine("Error sending accept message back to pending member..." + ex.GetType().ToString()); }
            finally { panel.Controls.Remove(this); W4ShareServer.Server.PendingMembers.Remove(this.memberInfo.IPAddress); }
        }
    }
}

