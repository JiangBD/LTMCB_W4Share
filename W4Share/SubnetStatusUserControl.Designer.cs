namespace W4Share
{
    partial class SubnetStatusUserControl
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
            splitContainer1 = new SplitContainer();
            lbServerInfo = new Label();
            label1 = new Label();
            pnCurrentSubnetMembers = new Panel();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.BorderStyle = BorderStyle.FixedSingle;
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(lbServerInfo);
            splitContainer1.Panel1.Controls.Add(label1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(pnCurrentSubnetMembers);
            splitContainer1.Panel2.Controls.Add(label2);
            splitContainer1.Size = new Size(930, 569);
            splitContainer1.SplitterDistance = 365;
            splitContainer1.TabIndex = 0;
            // 
            // lbServerInfo
            // 
            lbServerInfo.AutoSize = true;
            lbServerInfo.Location = new Point(3, 60);
            lbServerInfo.Name = "lbServerInfo";
            lbServerInfo.Size = new Size(59, 25);
            lbServerInfo.TabIndex = 1;
            lbServerInfo.Text = "label3";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 14F, FontStyle.Bold);
            label1.Location = new Point(3, 10);
            label1.Name = "label1";
            label1.Size = new Size(92, 32);
            label1.TabIndex = 0;
            label1.Text = "Server";
            // 
            // pnCurrentSubnetMembers
            // 
            pnCurrentSubnetMembers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnCurrentSubnetMembers.AutoScroll = true;
            pnCurrentSubnetMembers.Location = new Point(3, 60);
            pnCurrentSubnetMembers.Name = "pnCurrentSubnetMembers";
            pnCurrentSubnetMembers.Size = new Size(553, 504);
            pnCurrentSubnetMembers.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 14F, FontStyle.Bold);
            label2.Location = new Point(3, 10);
            label2.Name = "label2";
            label2.Size = new Size(266, 32);
            label2.TabIndex = 1;
            label2.Text = "Thành Viên Hiện Tại";
            // 
            // SubnetStatusUserControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(splitContainer1);
            Name = "SubnetStatusUserControl";
            Size = new Size(930, 569);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private Label label1;
        private Label label2;
        private Label lbServerInfo;
        private Panel pnCurrentSubnetMembers;
    }
}
