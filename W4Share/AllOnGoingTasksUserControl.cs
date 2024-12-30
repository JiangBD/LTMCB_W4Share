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
    public partial class AllOnGoingTasksUserControl : UserControl, IUpdatable
    {
        private Dictionary<string, OnGoingTaskUserControl> UserControlDict = new Dictionary<string, OnGoingTaskUserControl>();
        public AllOnGoingTasksUserControl()
        {
            InitializeComponent();
        }

        public void LoadTasks()
        {
            if (W4ShareReceiver.Receiver.IsReceiving)
                LoadReceiveTasks();
            else if (W4ShareSender.Sender.IsSending)
                LoadSendTasks();
            else { }

        }
        private void LoadReceiveTasks()
        {
            List<W4ShareTask> receiveTasksList = W4ShareReceiver.Receiver.OnGoingTasks.Values.ToList();
            List<string> keys = W4ShareReceiver.Receiver.OnGoingTasks.Keys.ToList();
            for (int i = receiveTasksList.Count - 1; i >= 0; i--)
            {
                OnGoingTaskUserControl uc = new OnGoingTaskUserControl(receiveTasksList[i]);
                uc.Tag = keys[i];
                pnMainContent.Controls.Add(uc);
                uc.Dock = DockStyle.Top;
                UserControlDict.Add(keys[i], uc);
            }

        }
        private void LoadSendTasks()
        {
            List<W4ShareTask> receiveTasksList = W4ShareSender.Sender.OnGoingTasks.Values.ToList();
            List<string> keys = W4ShareSender.Sender.OnGoingTasks.Keys.ToList();
            for (int i = receiveTasksList.Count - 1; i >= 0; i--)
            {
                OnGoingTaskUserControl uc = new OnGoingTaskUserControl(receiveTasksList[i]);
                uc.Tag = keys[i];
                pnMainContent.Controls.Add(uc);
                uc.Dock = DockStyle.Top;
                UserControlDict.Add(keys[i], uc);
            }
        }
        public void UpdateDisplay(string instruction)
        {
            string[] fields = instruction.Split(":::");
            if (fields[0].Equals("progress")) // .UpdateDisplay($"progress:::{IPAddr}:::{progress}");
            {
                string IPAddr = fields[1];
                int progress = int.Parse(fields[2]);
                if (UserControlDict.ContainsKey ( IPAddr)) UserControlDict[IPAddr].UpdateProgress(progress);
                return;
            }
            if (fields[0].Equals("canceled")) // .UpdateDisplay($"canceled:::{IPAddr}");
            {
                string IPAddr = fields[1];
                if (UserControlDict.ContainsKey(IPAddr)) UserControlDict[IPAddr].CancelTask();
                return;
            }
            if (fields[0].Equals("failure")) // .UpdateDisplay($"failure:::{IPAddr}");
            {
                string IPAddr = fields[1];
                if (UserControlDict.ContainsKey(IPAddr)) UserControlDict[IPAddr].MarkAsFailure();
                return;
            }
        }
        public void ShowDialog(string instruction) { }

        private void AllOnGoingTasksUserControl_ParentChanged(object sender, EventArgs e)
        {
            if (this.Parent != null) LoadTasks();
        }
    }
}
