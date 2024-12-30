namespace W4Share
{
    partial class ChooseReceiversForm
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
            checkedListBox1 = new CheckedListBox();
            label1 = new Label();
            btConfirm = new Button();
            SuspendLayout();
            // 
            // checkedListBox1
            // 
            checkedListBox1.Font = new Font("Segoe UI", 10F);
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Location = new Point(12, 57);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(360, 252);
            checkedListBox1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(1, 18);
            label1.Name = "label1";
            label1.Size = new Size(297, 28);
            label1.TabIndex = 1;
            label1.Text = "Chọn một hay nhiều người nhận:";
            // 
            // btConfirm
            // 
            btConfirm.Font = new Font("Segoe UI", 11F);
            btConfirm.Location = new Point(111, 319);
            btConfirm.Name = "btConfirm";
            btConfirm.Size = new Size(140, 41);
            btConfirm.TabIndex = 2;
            btConfirm.Text = "Xác Nhận";
            btConfirm.UseVisualStyleBackColor = true;
            btConfirm.Click += btConfirm_Click;
            // 
            // ChooseReceiversForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(378, 364);
            Controls.Add(btConfirm);
            Controls.Add(label1);
            Controls.Add(checkedListBox1);
            Name = "ChooseReceiversForm";
            Text = "Chọn Người Nhận";
            FormClosed += ChooseReceiversForm_FormClosed;
            VisibleChanged += ChooseReceiversForm_VisibleChanged;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckedListBox checkedListBox1;
        private Label label1;
        private Button btConfirm;
    }
}