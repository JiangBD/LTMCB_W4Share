namespace W4Share
{
    partial class SubnetMemberUserControl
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
            btRejectMember = new Button();
            btAcceptMember = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btRejectMember
            // 
            btRejectMember.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btRejectMember.Font = new Font("Segoe UI", 11F);
            btRejectMember.Location = new Point(603, 174);
            btRejectMember.Name = "btRejectMember";
            btRejectMember.Size = new Size(150, 35);
            btRejectMember.TabIndex = 6;
            btRejectMember.Text = "Từ Chối";
            btRejectMember.UseVisualStyleBackColor = true;
            btRejectMember.Click += btRejectMember_Click;
            // 
            // btAcceptMember
            // 
            btAcceptMember.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btAcceptMember.Font = new Font("Segoe UI", 11F);
            btAcceptMember.Location = new Point(154, 171);
            btAcceptMember.Name = "btAcceptMember";
            btAcceptMember.Size = new Size(150, 36);
            btAcceptMember.TabIndex = 5;
            btAcceptMember.Text = "Chấp Nhận";
            btAcceptMember.UseVisualStyleBackColor = true;
            btAcceptMember.Click += btAcceptMember_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(0, 25);
            label1.TabIndex = 4;
            label1.UseMnemonic = false;
            // 
            // SubnetMemberUserControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightYellow;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(btRejectMember);
            Controls.Add(btAcceptMember);
            Controls.Add(label1);
            Name = "SubnetMemberUserControl";
            Size = new Size(854, 217);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button btRejectMember;
        private Button btAcceptMember;
    }
}
