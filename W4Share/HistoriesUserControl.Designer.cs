namespace W4Share
{
    partial class HistoriesUserControl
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
            tabControl1 = new TabControl();
            tpReceive = new TabPage();
            lvReceive = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            tpSend = new TabPage();
            lvSend = new ListView();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            tpAllPartners = new TabPage();
            lvAllPartners = new ListView();
            columnHeader8 = new ColumnHeader();
            columnHeader9 = new ColumnHeader();
            columnHeader10 = new ColumnHeader();
            tabControl1.SuspendLayout();
            tpReceive.SuspendLayout();
            tpSend.SuspendLayout();
            tpAllPartners.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tpReceive);
            tabControl1.Controls.Add(tpSend);
            tabControl1.Controls.Add(tpAllPartners);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(855, 568);
            tabControl1.TabIndex = 0;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // tpReceive
            // 
            tpReceive.Controls.Add(lvReceive);
            tpReceive.Location = new Point(4, 34);
            tpReceive.Name = "tpReceive";
            tpReceive.Padding = new Padding(3);
            tpReceive.Size = new Size(847, 530);
            tpReceive.TabIndex = 0;
            tpReceive.Text = "               NHẬN               ";
            tpReceive.UseVisualStyleBackColor = true;
            // 
            // lvReceive
            // 
            lvReceive.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvReceive.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4 });
            lvReceive.FullRowSelect = true;
            lvReceive.Location = new Point(3, 69);
            lvReceive.MultiSelect = false;
            lvReceive.Name = "lvReceive";
            lvReceive.Size = new Size(841, 458);
            lvReceive.TabIndex = 0;
            lvReceive.UseCompatibleStateImageBehavior = false;
            lvReceive.View = View.Details;
            lvReceive.MouseDoubleClick += lvReceive_MouseDoubleClick;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "MemberID";
            columnHeader1.Width = 120;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Thời gian";
            columnHeader2.Width = 210;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Chi tiết";
            columnHeader3.Width = 230;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Vị trí";
            columnHeader4.Width = 240;
            // 
            // tpSend
            // 
            tpSend.Controls.Add(lvSend);
            tpSend.Location = new Point(4, 34);
            tpSend.Name = "tpSend";
            tpSend.Padding = new Padding(3);
            tpSend.Size = new Size(847, 530);
            tpSend.TabIndex = 1;
            tpSend.Text = "               GỬI               ";
            tpSend.UseVisualStyleBackColor = true;
            // 
            // lvSend
            // 
            lvSend.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvSend.Columns.AddRange(new ColumnHeader[] { columnHeader5, columnHeader6, columnHeader7 });
            lvSend.FullRowSelect = true;
            lvSend.Location = new Point(3, 79);
            lvSend.MultiSelect = false;
            lvSend.Name = "lvSend";
            lvSend.Size = new Size(838, 448);
            lvSend.TabIndex = 1;
            lvSend.UseCompatibleStateImageBehavior = false;
            lvSend.View = View.Details;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "MemberID";
            columnHeader5.Width = 120;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Thời gian";
            columnHeader6.Width = 210;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "Chi tiết";
            columnHeader7.Width = 280;
            // 
            // tpAllPartners
            // 
            tpAllPartners.Controls.Add(lvAllPartners);
            tpAllPartners.Location = new Point(4, 34);
            tpAllPartners.Name = "tpAllPartners";
            tpAllPartners.Padding = new Padding(3);
            tpAllPartners.Size = new Size(847, 530);
            tpAllPartners.TabIndex = 2;
            tpAllPartners.Text = "          CÁC THÀNH VIÊN          ";
            tpAllPartners.UseVisualStyleBackColor = true;
            // 
            // lvAllPartners
            // 
            lvAllPartners.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvAllPartners.Columns.AddRange(new ColumnHeader[] { columnHeader8, columnHeader9, columnHeader10 });
            lvAllPartners.FullRowSelect = true;
            lvAllPartners.Location = new Point(4, 78);
            lvAllPartners.MultiSelect = false;
            lvAllPartners.Name = "lvAllPartners";
            lvAllPartners.Size = new Size(838, 446);
            lvAllPartners.TabIndex = 2;
            lvAllPartners.UseCompatibleStateImageBehavior = false;
            lvAllPartners.View = View.Details;
            // 
            // columnHeader8
            // 
            columnHeader8.Text = "MemberID";
            columnHeader8.Width = 120;
            // 
            // columnHeader9
            // 
            columnHeader9.Text = "Họ và tên";
            columnHeader9.Width = 210;
            // 
            // columnHeader10
            // 
            columnHeader10.Text = "Chi tiết";
            columnHeader10.Width = 280;
            // 
            // HistoriesUserControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tabControl1);
            Name = "HistoriesUserControl";
            Size = new Size(855, 568);
            ParentChanged += HistoriesUserControl_ParentChanged;
            tabControl1.ResumeLayout(false);
            tpReceive.ResumeLayout(false);
            tpSend.ResumeLayout(false);
            tpAllPartners.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tpReceive;
        private TabPage tpSend;
        private ListView lvReceive;
        private ListView lvSend;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
        private TabPage tpAllPartners;
        private ListView lvAllPartners;
        private ColumnHeader columnHeader8;
        private ColumnHeader columnHeader9;
        private ColumnHeader columnHeader10;
    }
}
