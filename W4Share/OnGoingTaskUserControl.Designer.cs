namespace W4Share
{
    partial class OnGoingTaskUserControl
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
            lbPartnerInfo = new Label();
            lbPercentage = new Label();
            lbFileInfo = new Label();
            btCancel = new Button();
            lbStatus = new Label();
            SuspendLayout();
            // 
            // progressBar1
            // 
            progressBar1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progressBar1.BackColor = Color.Green;
            progressBar1.Location = new Point(17, 109);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(667, 47);
            progressBar1.TabIndex = 0;
            // 
            // lbPartnerInfo
            // 
            lbPartnerInfo.AutoSize = true;
            lbPartnerInfo.Location = new Point(17, 0);
            lbPartnerInfo.Name = "lbPartnerInfo";
            lbPartnerInfo.Size = new Size(59, 25);
            lbPartnerInfo.TabIndex = 1;
            lbPartnerInfo.Text = "label1";
            // 
            // lbPercentage
            // 
            lbPercentage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbPercentage.AutoSize = true;
            lbPercentage.Location = new Point(690, 121);
            lbPercentage.Name = "lbPercentage";
            lbPercentage.Size = new Size(59, 25);
            lbPercentage.TabIndex = 2;
            lbPercentage.Text = "label2";
            // 
            // lbFileInfo
            // 
            lbFileInfo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lbFileInfo.AutoSize = true;
            lbFileInfo.Location = new Point(17, 159);
            lbFileInfo.Name = "lbFileInfo";
            lbFileInfo.Size = new Size(59, 25);
            lbFileInfo.TabIndex = 3;
            lbFileInfo.Text = "label3";
            // 
            // btCancel
            // 
            btCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btCancel.BackgroundImage = Properties.Resources.cancel;
            btCancel.BackgroundImageLayout = ImageLayout.Stretch;
            btCancel.Font = new Font("Segoe UI", 12F);
            btCancel.Location = new Point(728, 0);
            btCancel.Name = "btCancel";
            btCancel.Size = new Size(38, 40);
            btCancel.TabIndex = 4;
            btCancel.UseVisualStyleBackColor = true;
            btCancel.Click += btCancel_Click;
            // 
            // lbStatus
            // 
            lbStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbStatus.AutoSize = true;
            lbStatus.Location = new Point(634, 159);
            lbStatus.Name = "lbStatus";
            lbStatus.Size = new Size(139, 25);
            lbStatus.TabIndex = 5;
            lbStatus.Text = "Đang chuẩn bị...";
            // 
            // OnGoingTaskUserControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cornsilk;
            Controls.Add(lbStatus);
            Controls.Add(btCancel);
            Controls.Add(lbFileInfo);
            Controls.Add(lbPercentage);
            Controls.Add(lbPartnerInfo);
            Controls.Add(progressBar1);
            Name = "OnGoingTaskUserControl";
            Size = new Size(769, 192);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar progressBar1;
        private Label lbPartnerInfo;
        private Label lbPercentage;
        private Label lbFileInfo;
        private Button btCancel;
        private Label lbStatus;
    }
}
