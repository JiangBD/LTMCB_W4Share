namespace W4Share
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tabControl1 = new TabControl();
            tpStation = new TabPage();
            pnTitle = new Panel();
            lbTitle = new Label();
            pnStationContent = new Panel();
            panel1 = new Panel();
            btHistory = new Button();
            btCurrentTasks = new Button();
            btPendingFiles = new Button();
            btSendFiles = new Button();
            btStationInfo = new Button();
            pictureBox1 = new PictureBox();
            tpServer = new TabPage();
            toolTip1 = new ToolTip(components);
            tabControl1.SuspendLayout();
            tpStation.SuspendLayout();
            pnTitle.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tpStation);
            tabControl1.Controls.Add(tpServer);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(960, 571);
            tabControl1.TabIndex = 0;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // tpStation
            // 
            tpStation.Controls.Add(pnTitle);
            tpStation.Controls.Add(pnStationContent);
            tpStation.Controls.Add(panel1);
            tpStation.Location = new Point(4, 34);
            tpStation.Name = "tpStation";
            tpStation.Padding = new Padding(3);
            tpStation.Size = new Size(952, 533);
            tpStation.TabIndex = 0;
            tpStation.Text = "                    THÀNH VIÊN                    ";
            tpStation.UseVisualStyleBackColor = true;
            // 
            // pnTitle
            // 
            pnTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnTitle.BackColor = SystemColors.GradientInactiveCaption;
            pnTitle.Controls.Add(lbTitle);
            pnTitle.Location = new Point(260, 6);
            pnTitle.Name = "pnTitle";
            pnTitle.Size = new Size(688, 56);
            pnTitle.TabIndex = 2;
            // 
            // lbTitle
            // 
            lbTitle.AutoSize = true;
            lbTitle.Font = new Font("Segoe UI", 14F);
            lbTitle.Location = new Point(0, 11);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(231, 38);
            lbTitle.TabIndex = 0;
            lbTitle.Text = "Thông Tin Chung";
            // 
            // pnStationContent
            // 
            pnStationContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnStationContent.AutoScroll = true;
            pnStationContent.BackColor = SystemColors.Window;
            pnStationContent.Location = new Point(261, 58);
            pnStationContent.Name = "pnStationContent";
            pnStationContent.Size = new Size(688, 469);
            pnStationContent.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.Controls.Add(btHistory);
            panel1.Controls.Add(btCurrentTasks);
            panel1.Controls.Add(btPendingFiles);
            panel1.Controls.Add(btSendFiles);
            panel1.Controls.Add(btStationInfo);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(6, 6);
            panel1.Name = "panel1";
            panel1.Size = new Size(252, 521);
            panel1.TabIndex = 0;
            // 
            // btHistory
            // 
            btHistory.Location = new Point(2, 422);
            btHistory.Name = "btHistory";
            btHistory.Size = new Size(250, 54);
            btHistory.TabIndex = 5;
            btHistory.Text = "Lịch Sử";
            btHistory.UseVisualStyleBackColor = true;
            btHistory.Click += btHistory_Click;
            // 
            // btCurrentTasks
            // 
            btCurrentTasks.Location = new Point(2, 362);
            btCurrentTasks.Name = "btCurrentTasks";
            btCurrentTasks.Size = new Size(250, 54);
            btCurrentTasks.TabIndex = 4;
            btCurrentTasks.Text = "Đang Diễn Ra";
            btCurrentTasks.UseVisualStyleBackColor = true;
            btCurrentTasks.Click += btCurrentTasks_Click;
            // 
            // btPendingFiles
            // 
            btPendingFiles.Location = new Point(3, 302);
            btPendingFiles.Name = "btPendingFiles";
            btPendingFiles.Size = new Size(249, 54);
            btPendingFiles.TabIndex = 3;
            btPendingFiles.Text = "File Đang Chờ";
            btPendingFiles.UseVisualStyleBackColor = true;
            btPendingFiles.Click += btPendingFiles_Click;
            // 
            // btSendFiles
            // 
            btSendFiles.Location = new Point(2, 242);
            btSendFiles.Name = "btSendFiles";
            btSendFiles.Size = new Size(250, 54);
            btSendFiles.TabIndex = 2;
            btSendFiles.Text = "Gửi File";
            btSendFiles.UseVisualStyleBackColor = true;
            btSendFiles.Click += btSendFiles_Click;
            // 
            // btStationInfo
            // 
            btStationInfo.Location = new Point(2, 182);
            btStationInfo.Name = "btStationInfo";
            btStationInfo.Size = new Size(250, 54);
            btStationInfo.TabIndex = 1;
            btStationInfo.Text = "Thông Tin Thành Viên";
            btStationInfo.UseVisualStyleBackColor = true;
            btStationInfo.Click += btStationInfo_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.laptop;
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(252, 134);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // tpServer
            // 
            tpServer.Location = new Point(4, 34);
            tpServer.Name = "tpServer";
            tpServer.Padding = new Padding(3);
            tpServer.Size = new Size(952, 533);
            tpServer.TabIndex = 1;
            tpServer.Text = "                    SERVER                    ";
            tpServer.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(960, 571);
            Controls.Add(tabControl1);
            Name = "MainForm";
            Text = "W4Share";
            FormClosed += MainForm_FormClosed;
            Load += MainForm_Load;
            tabControl1.ResumeLayout(false);
            tpStation.ResumeLayout(false);
            pnTitle.ResumeLayout(false);
            pnTitle.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tpStation;
        private TabPage tpServer;
        private Panel panel1;
        private Button btSendFiles;
        private Button btStationInfo;
        private PictureBox pictureBox1;
        private Button btCurrentTasks;
        private Button btPendingFiles;
        private Panel pnStationContent;
        private Panel pnTitle;
        private Label lbTitle;
        private Button btHistory;
        private ToolTip toolTip1;
    }
}
