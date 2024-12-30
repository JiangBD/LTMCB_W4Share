namespace W4Share
{
    partial class ZippingUserControl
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
            pBar = new ProgressBar();
            label1 = new Label();
            SuspendLayout();
            // 
            // pBar
            // 
            pBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pBar.BackColor = Color.Green;
            pBar.Location = new Point(3, 219);
            pBar.Name = "pBar";
            pBar.Size = new Size(646, 40);
            pBar.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 160);
            label1.Name = "label1";
            label1.Size = new Size(0, 25);
            label1.TabIndex = 1;
            // 
            // ZippingUserControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            Controls.Add(label1);
            Controls.Add(pBar);
            Name = "ZippingUserControl";
            Size = new Size(652, 431);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBox1;
        private ProgressBar pBar;
        private Label label1;
    }
}
