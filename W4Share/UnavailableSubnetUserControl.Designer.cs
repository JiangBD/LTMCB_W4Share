namespace W4Share
{
    partial class UnavailableSubnetUserControl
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
            button1 = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Font = new Font("Segoe UI", 12F);
            button1.Image = Properties.Resources.reload__Custom_1;
            button1.Location = new Point(266, 245);
            button1.Name = "button1";
            button1.Size = new Size(150, 61);
            button1.TabIndex = 0;
            button1.Text = "Thử Lại";
            button1.TextImageRelation = TextImageRelation.ImageBeforeText;
            button1.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(126, 210);
            label1.Name = "label1";
            label1.Size = new Size(529, 32);
            label1.TabIndex = 1;
            label1.Text = "Mạng nhóm hiện đang bận, vui lòng thử lại sau.";
            // 
            // UnavailableSubnetUserControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "UnavailableSubnetUserControl";
            Size = new Size(694, 490);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
    }
}
