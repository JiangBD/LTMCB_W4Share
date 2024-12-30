namespace W4Share
{
    partial class SetDataUsageQuotaForm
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
            numericUpDown1 = new NumericUpDown();
            label1 = new Label();
            toolTip1 = new ToolTip(components);
            btSetQuota = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // numericUpDown1
            // 
            numericUpDown1.Font = new Font("Segoe UI", 11F);
            numericUpDown1.Location = new Point(160, 58);
            numericUpDown1.Maximum = new decimal(new int[] { 3000, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 45, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(102, 37);
            numericUpDown1.TabIndex = 0;
            numericUpDown1.TextAlign = HorizontalAlignment.Center;
            numericUpDown1.Value = new decimal(new int[] { 500, 0, 0, 0 });
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(268, 65);
            label1.Name = "label1";
            label1.Size = new Size(46, 30);
            label1.TabIndex = 1;
            label1.Text = "MB";
            // 
            // btSetQuota
            // 
            btSetQuota.Font = new Font("Segoe UI", 11F);
            btSetQuota.Location = new Point(160, 117);
            btSetQuota.Name = "btSetQuota";
            btSetQuota.Size = new Size(154, 45);
            btSetQuota.TabIndex = 2;
            btSetQuota.Text = "Đặt Giới Hạn";
            btSetQuota.UseVisualStyleBackColor = true;
            btSetQuota.Click += btSetQuota_Click;
            // 
            // SetDataUsageQuotaForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(501, 259);
            Controls.Add(btSetQuota);
            Controls.Add(label1);
            Controls.Add(numericUpDown1);
            Name = "SetDataUsageQuotaForm";
            Text = "Đặt Giới Hạn Lưu Lượng";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numericUpDown1;
        private Label label1;
        private ToolTip toolTip1;
        private Button btSetQuota;
    }
}