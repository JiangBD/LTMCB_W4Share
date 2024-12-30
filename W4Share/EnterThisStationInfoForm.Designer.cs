namespace W4Share
{
    partial class EnterThisStationInfoForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tbMemberID = new TextBox();
            tbFullName = new TextBox();
            tbDetails = new TextBox();
            tt = new ToolTip(components);
            btSaveInfo = new Button();
            SuspendLayout();
            // 
            // tbMemberID
            // 
            tbMemberID.Font = new Font("Segoe UI", 12F);
            tbMemberID.Location = new Point(116, 56);
            tbMemberID.MaxLength = 11;
            tbMemberID.Name = "tbMemberID";
            tbMemberID.PlaceholderText = "MemberID";
            tbMemberID.Size = new Size(313, 39);
            tbMemberID.TabIndex = 0;
            // 
            // tbFullName
            // 
            tbFullName.Font = new Font("Segoe UI", 12F);
            tbFullName.Location = new Point(116, 101);
            tbFullName.Name = "tbFullName";
            tbFullName.PlaceholderText = "Họ và tên";
            tbFullName.Size = new Size(313, 39);
            tbFullName.TabIndex = 1;
            // 
            // tbDetails
            // 
            tbDetails.Font = new Font("Segoe UI", 12F);
            tbDetails.Location = new Point(116, 146);
            tbDetails.Name = "tbDetails";
            tbDetails.PlaceholderText = "Thông tin thêm";
            tbDetails.Size = new Size(313, 39);
            tbDetails.TabIndex = 2;
            // 
            // btSaveInfo
            // 
            btSaveInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btSaveInfo.Location = new Point(116, 191);
            btSaveInfo.Name = "btSaveInfo";
            btSaveInfo.Size = new Size(313, 34);
            btSaveInfo.TabIndex = 3;
            btSaveInfo.Text = "LƯU";
            btSaveInfo.UseVisualStyleBackColor = true;
            btSaveInfo.Click += btSaveInfo_Click;
            // 
            // EnterThisStationInfoForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(638, 322);
            Controls.Add(btSaveInfo);
            Controls.Add(tbDetails);
            Controls.Add(tbFullName);
            Controls.Add(tbMemberID);
            Name = "EnterThisStationInfoForm";
            Text = "Nhập Thông Tin Của Bạn";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbMemberID;
        private TextBox tbFullName;
        private TextBox tbDetails;
        private ToolTip tt;
        private Button btSaveInfo;
    }
}