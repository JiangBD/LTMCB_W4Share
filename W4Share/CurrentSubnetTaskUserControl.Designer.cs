namespace W4Share
{
    partial class CurrentSubnetTaskUserControl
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
            btCancel = new Button();
            lbTaskInfo = new Label();
            lbHappening = new Label();
            SuspendLayout();
            // 
            // btCancel
            // 
            btCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btCancel.BackgroundImage = Properties.Resources.cancel;
            btCancel.BackgroundImageLayout = ImageLayout.Stretch;
            btCancel.Font = new Font("Segoe UI", 12F);
            btCancel.Location = new Point(703, 3);
            btCancel.Name = "btCancel";
            btCancel.Size = new Size(38, 40);
            btCancel.TabIndex = 5;
            btCancel.UseVisualStyleBackColor = true;
            btCancel.Click += btCancel_Click;
            // 
            // lbTaskInfo
            // 
            lbTaskInfo.AutoSize = true;
            lbTaskInfo.Font = new Font("Segoe UI", 10F);
            lbTaskInfo.Location = new Point(3, 3);
            lbTaskInfo.Name = "lbTaskInfo";
            lbTaskInfo.Size = new Size(65, 28);
            lbTaskInfo.TabIndex = 7;
            lbTaskInfo.Text = "label1";
            // 
            // lbHappening
            // 
            lbHappening.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lbHappening.AutoSize = true;
            lbHappening.Font = new Font("Segoe UI", 10F);
            lbHappening.Location = new Point(596, 161);
            lbHappening.Name = "lbHappening";
            lbHappening.Size = new Size(136, 28);
            lbHappening.TabIndex = 8;
            lbHappening.Text = "Đang diễn ra...";
            // 
            // CurrentSubnetTaskUserControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tan;
            Controls.Add(lbHappening);
            Controls.Add(lbTaskInfo);
            Controls.Add(btCancel);
            Name = "CurrentSubnetTaskUserControl";
            Size = new Size(744, 200);
            ParentChanged += CurrentSubnetTaskUserControl_ParentChanged;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btCancel;
        private Label lbTaskInfo;
        private Label lbHappening;
    }
}
