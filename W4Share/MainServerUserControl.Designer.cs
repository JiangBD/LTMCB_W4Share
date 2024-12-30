namespace W4Share
{
    partial class MainServerUserControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainServerUserControl));
            panel2 = new Panel();
            btPendingSendRequests = new Button();
            btOnGoingTasks = new Button();
            btTrafficTracking = new Button();
            btPendingMembers = new Button();
            btSubnetStatus = new Button();
            pictureBox2 = new PictureBox();
            pnMainContent = new Panel();
            panel1 = new Panel();
            lbTitle = new Label();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel2.BackColor = Color.DarkOrange;
            panel2.Controls.Add(btPendingSendRequests);
            panel2.Controls.Add(btOnGoingTasks);
            panel2.Controls.Add(btTrafficTracking);
            panel2.Controls.Add(btPendingMembers);
            panel2.Controls.Add(btSubnetStatus);
            panel2.Controls.Add(pictureBox2);
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(255, 618);
            panel2.TabIndex = 2;
            // 
            // btPendingSendRequests
            // 
            btPendingSendRequests.Location = new Point(0, 260);
            btPendingSendRequests.Name = "btPendingSendRequests";
            btPendingSendRequests.Size = new Size(255, 54);
            btPendingSendRequests.TabIndex = 5;
            btPendingSendRequests.Text = "File Đang Chờ";
            btPendingSendRequests.UseVisualStyleBackColor = true;
            btPendingSendRequests.Click += btPendingSendRequests_Click;
            // 
            // btOnGoingTasks
            // 
            btOnGoingTasks.Location = new Point(0, 320);
            btOnGoingTasks.Name = "btOnGoingTasks";
            btOnGoingTasks.Size = new Size(255, 54);
            btOnGoingTasks.TabIndex = 4;
            btOnGoingTasks.Text = "Đang Diễn Ra";
            btOnGoingTasks.UseVisualStyleBackColor = true;
            btOnGoingTasks.Click += btOnGoingTasks_Click;
            // 
            // btTrafficTracking
            // 
            btTrafficTracking.Location = new Point(0, 380);
            btTrafficTracking.Name = "btTrafficTracking";
            btTrafficTracking.Size = new Size(255, 54);
            btTrafficTracking.TabIndex = 3;
            btTrafficTracking.Text = "Giới Hạn Lưu Lượng";
            btTrafficTracking.UseVisualStyleBackColor = true;
            btTrafficTracking.Click += btTrafficTracking_Click;
            // 
            // btPendingMembers
            // 
            btPendingMembers.Location = new Point(0, 200);
            btPendingMembers.Name = "btPendingMembers";
            btPendingMembers.Size = new Size(255, 54);
            btPendingMembers.TabIndex = 2;
            btPendingMembers.Text = "Thành Viên Đang Chờ";
            btPendingMembers.UseVisualStyleBackColor = true;
            btPendingMembers.Click += btPendingMembers_Click;
            // 
            // btSubnetStatus
            // 
            btSubnetStatus.Location = new Point(0, 140);
            btSubnetStatus.Name = "btSubnetStatus";
            btSubnetStatus.Size = new Size(255, 54);
            btSubnetStatus.TabIndex = 1;
            btSubnetStatus.Text = "Trạng Thái Mạng Nhóm";
            btSubnetStatus.UseVisualStyleBackColor = true;
            btSubnetStatus.Click += btSubnetStatus_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox2.Dock = DockStyle.Top;
            pictureBox2.Location = new Point(0, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(255, 134);
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // pnMainContent
            // 
            pnMainContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnMainContent.AutoScroll = true;
            pnMainContent.BackColor = Color.Pink;
            pnMainContent.Location = new Point(258, 58);
            pnMainContent.Name = "pnMainContent";
            pnMainContent.Size = new Size(798, 563);
            pnMainContent.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.YellowGreen;
            panel1.Controls.Add(lbTitle);
            panel1.Location = new Point(258, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(798, 59);
            panel1.TabIndex = 4;
            // 
            // lbTitle
            // 
            lbTitle.AutoSize = true;
            lbTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lbTitle.ForeColor = Color.Purple;
            lbTitle.Location = new Point(6, 11);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(261, 32);
            lbTitle.TabIndex = 0;
            lbTitle.Text = "Thành Viên Đang Chờ";
            // 
            // MainServerUserControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(pnMainContent);
            Controls.Add(panel2);
            Name = "MainServerUserControl";
            Size = new Size(1056, 621);
            Resize += MainServerUserControl_Resize;
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private Button btTrafficTracking;
        private Button btPendingMembers;
        private Button btSubnetStatus;
        private PictureBox pictureBox2;
        private Panel pnMainContent;
        private Panel panel1;
        private Label lbTitle;
        private Button btOnGoingTasks;
        private Button btPendingSendRequests;
    }
}
