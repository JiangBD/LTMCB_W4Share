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
    public partial class DataUsageUserControl : UserControl, IUpdatable
    {
        public DataUsageUserControl()
        {
            InitializeComponent();
        }
        public void ShowStatistics()
        {
            int quota = W4ShareServer.Server.DataUsageQuota;
            int usageTillNow = W4ShareServer.Server.DataUsageUntilNow;
            int remainder = quota - usageTillNow;
            double costrate = W4ShareServer.Server.Statistics.CostRate;
            DateTime dt = W4ShareServer.Server.Statistics.LastMeasuredTime;
            string hour = dt.Hour >= 10 ? dt.Hour.ToString() : "0" + dt.Hour.ToString();
            string minute = dt.Minute >= 10 ? dt.Minute.ToString() : "0" + dt.Minute.ToString();
            string dateTimeStr = $"{dt.Day}/{dt.Month}/{dt.Year} {hour}:{minute}";
            Invoke(() =>
            {
                
                lbDataInfo.Text = $"Ban đầu: {quota / 1000000} MB\n" +
                    $"Đã dùng: {usageTillNow / 1000000} MB\n" + $"Còn lại: {(quota - usageTillNow) / 1000000} MB\n"
                    + $"Cost rate: {costrate} ({dateTimeStr})";
                long perc = (long)usageTillNow * 100 / quota;
                lbUsedPercentage.Text = $"{perc}%";
                progressBar1.Value = (int)perc;
            });
        }
        private void DataUsageUserControl_ParentChanged(object sender, EventArgs e)
        {
            if (this.Parent != null)
            {
                ShowStatistics();
                TimeSpan difference = DateTime.Now - W4ShareServer.Server.Statistics.LastMeasuredTime;
                double minute = difference.TotalMinutes;
                if (minute > 15 || W4ShareServer.Server.Statistics.CostRate <= 1 ) 
                   Task.Run( () => { W4ShareServer.MeasureCostRate(); this.ShowStatistics(); });

            }
        }
        public void UpdateDisplay(string instruction) { }
        public void ShowDialog(string instruction) { }

        private void btResetQuota_Click(object sender, EventArgs e)
        {
            (new SetDataUsageQuotaForm(W4ShareServer.Server.DataUsageQuota/1000000,this)).ShowDialog();
        }
    }
}
