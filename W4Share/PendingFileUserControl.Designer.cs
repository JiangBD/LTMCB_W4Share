namespace W4Share
{
    partial class PendingFileUserControl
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
            btDeny = new Button();
            btGrantPermission = new Button();
            lbDetails = new Label();
            lbSize = new Label();
            lbSenderInfo = new Label();
            SuspendLayout();
            // 
            // btDeny
            // 
            btDeny.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btDeny.Font = new Font("Segoe UI", 10F);
            btDeny.Location = new Point(443, 153);
            btDeny.Name = "btDeny";
            btDeny.Size = new Size(156, 34);
            btDeny.TabIndex = 11;
            btDeny.Text = "Từ Chối";
            btDeny.UseVisualStyleBackColor = true;
            btDeny.Click += btDeny_Click;
            // 
            // btGrantPermission
            // 
            btGrantPermission.Font = new Font("Segoe UI", 10F);
            btGrantPermission.Location = new Point(42, 153);
            btGrantPermission.Name = "btGrantPermission";
            btGrantPermission.Size = new Size(156, 34);
            btGrantPermission.TabIndex = 10;
            btGrantPermission.Text = "Chấp Nhận";
            btGrantPermission.UseVisualStyleBackColor = true;
            btGrantPermission.Click += btGrantPermission_Click;
            // 
            // lbDetails
            // 
            lbDetails.AutoSize = true;
            lbDetails.Font = new Font("Segoe UI", 10F);
            lbDetails.Location = new Point(20, 99);
            lbDetails.Name = "lbDetails";
            lbDetails.Size = new Size(65, 28);
            lbDetails.TabIndex = 8;
            lbDetails.Text = "label1";
            // 
            // lbSize
            // 
            lbSize.AutoSize = true;
            lbSize.Font = new Font("Segoe UI", 10F);
            lbSize.Location = new Point(20, 60);
            lbSize.Name = "lbSize";
            lbSize.Size = new Size(65, 28);
            lbSize.TabIndex = 7;
            lbSize.Text = "label1";
            // 
            // lbSenderInfo
            // 
            lbSenderInfo.AutoSize = true;
            lbSenderInfo.Font = new Font("Segoe UI", 10F);
            lbSenderInfo.Location = new Point(20, 21);
            lbSenderInfo.Name = "lbSenderInfo";
            lbSenderInfo.Size = new Size(65, 28);
            lbSenderInfo.TabIndex = 6;
            lbSenderInfo.Text = "label1";
            // 
            // PendingFileUserControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(btDeny);
            Controls.Add(btGrantPermission);
            Controls.Add(lbDetails);
            Controls.Add(lbSize);
            Controls.Add(lbSenderInfo);
            Name = "PendingFileUserControl";
            Size = new Size(658, 206);
            ParentChanged += PendingFileUserControl_ParentChanged;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btDeny;
        private Button btGrantPermission;
        private Label lbDetails;
        private Label lbSize;
        private Label lbSenderInfo;
    }
}
