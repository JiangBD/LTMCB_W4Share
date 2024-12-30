namespace W4Share
{
    partial class StationInfoUserControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StationInfoUserControl));
            splitContainer1 = new SplitContainer();
            gbYourInfo = new GroupBox();
            btEdit = new Button();
            label1 = new Label();
            groupBox1 = new GroupBox();
            panel1 = new Panel();
            btJoinSubnet = new Button();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            gbYourInfo.SuspendLayout();
            groupBox1.SuspendLayout();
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
            splitContainer1.Panel1.Controls.Add(gbYourInfo);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(groupBox1);
            splitContainer1.Size = new Size(1113, 559);
            splitContainer1.SplitterDistance = 416;
            splitContainer1.TabIndex = 0;
            // 
            // gbYourInfo
            // 
            gbYourInfo.Controls.Add(btEdit);
            gbYourInfo.Controls.Add(label1);
            gbYourInfo.Dock = DockStyle.Fill;
            gbYourInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            gbYourInfo.Location = new Point(0, 0);
            gbYourInfo.Name = "gbYourInfo";
            gbYourInfo.Size = new Size(414, 557);
            gbYourInfo.TabIndex = 0;
            gbYourInfo.TabStop = false;
            gbYourInfo.Text = "Thông Tin Của Bạn";
            // 
            // btEdit
            // 
            btEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btEdit.BackgroundImage = Properties.Resources.penedit;
            btEdit.BackgroundImageLayout = ImageLayout.Stretch;
            btEdit.Location = new Point(358, 509);
            btEdit.Name = "btEdit";
            btEdit.Size = new Size(50, 45);
            btEdit.TabIndex = 1;
            btEdit.UseVisualStyleBackColor = true;
            btEdit.Click += btEdit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(6, 38);
            label1.Name = "label1";
            label1.Size = new Size(0, 30);
            label1.TabIndex = 0;
            label1.UseMnemonic = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(panel1);
            groupBox1.Controls.Add(btJoinSubnet);
            groupBox1.Controls.Add(label2);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(691, 557);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông Tin Mạng Nhóm";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.AutoScroll = true;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Location = new Point(1, 251);
            panel1.Name = "panel1";
            panel1.Size = new Size(684, 258);
            panel1.TabIndex = 3;
            panel1.Visible = false;
            // 
            // btJoinSubnet
            // 
            btJoinSubnet.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btJoinSubnet.BackgroundImage = (Image)resources.GetObject("btJoinSubnet.BackgroundImage");
            btJoinSubnet.BackgroundImageLayout = ImageLayout.Stretch;
            btJoinSubnet.Location = new Point(635, 509);
            btJoinSubnet.Name = "btJoinSubnet";
            btJoinSubnet.Size = new Size(50, 45);
            btJoinSubnet.TabIndex = 2;
            btJoinSubnet.UseVisualStyleBackColor = true;
            btJoinSubnet.Click += btJoinSubnet_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(6, 38);
            label2.Name = "label2";
            label2.Size = new Size(0, 30);
            label2.TabIndex = 1;
            label2.UseMnemonic = false;
            // 
            // StationInfoUserControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PeachPuff;
            Controls.Add(splitContainer1);
            Name = "StationInfoUserControl";
            Size = new Size(1113, 559);
            ParentChanged += StationInfoUserControl_ParentChanged;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            gbYourInfo.ResumeLayout(false);
            gbYourInfo.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private GroupBox gbYourInfo;
        private Label label1;
        private GroupBox groupBox1;
        private Label label2;
        private Button btEdit;
        private Button btJoinSubnet;
        private Panel panel1;
    }
}
