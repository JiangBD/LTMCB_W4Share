namespace W4Share
{
    partial class DataUsageUserControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            progressBar1 = new ProgressBar();
            lbUsedPercentage = new Label();
            groupBox1 = new GroupBox();
            lbDataInfo = new Label();
            btResetQuota = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // progressBar1
            // 
            progressBar1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progressBar1.BackColor = Color.DarkRed;
            progressBar1.ForeColor = Color.White;
            progressBar1.Location = new Point(3, 488);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(901, 41);
            progressBar1.TabIndex = 0;
            // 
            // lbUsedPercentage
            // 
            lbUsedPercentage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lbUsedPercentage.AutoSize = true;
            lbUsedPercentage.Location = new Point(32, 532);
            lbUsedPercentage.Name = "lbUsedPercentage";
            lbUsedPercentage.Size = new Size(37, 25);
            lbUsedPercentage.TabIndex = 1;
            lbUsedPercentage.Text = "0%";
            lbUsedPercentage.UseMnemonic = false;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.PeachPuff;
            groupBox1.Controls.Add(lbDataInfo);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(474, 425);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông Tin Về Lưu Lượng";
            // 
            // lbDataInfo
            // 
            lbDataInfo.AutoSize = true;
            lbDataInfo.Font = new Font("Times New Roman", 11F);
            lbDataInfo.Location = new Point(6, 35);
            lbDataInfo.Name = "lbDataInfo";
            lbDataInfo.Size = new Size(66, 25);
            lbDataInfo.TabIndex = 2;
            lbDataInfo.Text = "label1";
            // 
            // btResetQuota
            // 
            btResetQuota.Location = new Point(3, 434);
            btResetQuota.Name = "btResetQuota";
            btResetQuota.Size = new Size(262, 48);
            btResetQuota.TabIndex = 3;
            btResetQuota.Text = "Đặt Lại Giới Hạn Lưu Lượng";
            btResetQuota.UseVisualStyleBackColor = true;
            btResetQuota.Click += btResetQuota_Click;
            // 
            // DataUsageUserControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btResetQuota);
            Controls.Add(groupBox1);
            Controls.Add(lbUsedPercentage);
            Controls.Add(progressBar1);
            Name = "DataUsageUserControl";
            Size = new Size(907, 575);
            ParentChanged += DataUsageUserControl_ParentChanged;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar progressBar1;
        private Label lbUsedPercentage;
        private GroupBox groupBox1;
        private Label lbDataInfo;
        private Button btResetQuota;
    }
}
