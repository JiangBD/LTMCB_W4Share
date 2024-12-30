namespace W4Share
{
    partial class PendingSendRequestUserControl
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
            lbSenderInfo = new Label();
            lbSize = new Label();
            lbDetails = new Label();
            btGrantPermission = new Button();
            btDeny = new Button();
            lbEstimatedCost = new Label();
            SuspendLayout();
            // 
            // lbSenderInfo
            // 
            lbSenderInfo.AutoSize = true;
            lbSenderInfo.Font = new Font("Segoe UI", 10F);
            lbSenderInfo.Location = new Point(3, 9);
            lbSenderInfo.Name = "lbSenderInfo";
            lbSenderInfo.Size = new Size(65, 28);
            lbSenderInfo.TabIndex = 0;
            lbSenderInfo.Text = "label1";
            // 
            // lbSize
            // 
            lbSize.AutoSize = true;
            lbSize.Font = new Font("Segoe UI", 10F);
            lbSize.Location = new Point(3, 48);
            lbSize.Name = "lbSize";
            lbSize.Size = new Size(65, 28);
            lbSize.TabIndex = 1;
            lbSize.Text = "label1";
            // 
            // lbDetails
            // 
            lbDetails.AutoSize = true;
            lbDetails.Font = new Font("Segoe UI", 10F);
            lbDetails.Location = new Point(3, 87);
            lbDetails.Name = "lbDetails";
            lbDetails.Size = new Size(65, 28);
            lbDetails.TabIndex = 2;
            lbDetails.Text = "label1";
            // 
            // btGrantPermission
            // 
            btGrantPermission.Font = new Font("Segoe UI", 10F);
            btGrantPermission.Location = new Point(44, 175);
            btGrantPermission.Name = "btGrantPermission";
            btGrantPermission.Size = new Size(156, 34);
            btGrantPermission.TabIndex = 4;
            btGrantPermission.Text = "Chấp Nhận";
            btGrantPermission.UseVisualStyleBackColor = true;
            btGrantPermission.Click += btGrantPermission_Click;
            // 
            // btDeny
            // 
            btDeny.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btDeny.Font = new Font("Segoe UI", 10F);
            btDeny.Location = new Point(433, 175);
            btDeny.Name = "btDeny";
            btDeny.Size = new Size(156, 34);
            btDeny.TabIndex = 5;
            btDeny.Text = "Từ Chối";
            btDeny.UseVisualStyleBackColor = true;
            btDeny.Click += btDeny_Click;
            // 
            // lbEstimatedCost
            // 
            lbEstimatedCost.AutoSize = true;
            lbEstimatedCost.Font = new Font("Segoe UI", 10F);
            lbEstimatedCost.Location = new Point(3, 126);
            lbEstimatedCost.Name = "lbEstimatedCost";
            lbEstimatedCost.Size = new Size(65, 28);
            lbEstimatedCost.TabIndex = 6;
            lbEstimatedCost.Text = "label1";
            // 
            // PendingSendRequestUserControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            BorderStyle = BorderStyle.Fixed3D;
            Controls.Add(lbEstimatedCost);
            Controls.Add(btDeny);
            Controls.Add(btGrantPermission);
            Controls.Add(lbDetails);
            Controls.Add(lbSize);
            Controls.Add(lbSenderInfo);
            Name = "PendingSendRequestUserControl";
            Size = new Size(669, 218);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbSenderInfo;
        private Label lbSize;
        private Label lbDetails;
        private Label label3;
        private Button btGrantPermission;
        private Button btDeny;
        private Label lbEstimatedCost;
    }
}
