namespace W4Share
{
    partial class AllOnGoingTasksUserControl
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
            pnMainContent = new Panel();
            SuspendLayout();
            // 
            // pnMainContent
            // 
            pnMainContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnMainContent.Location = new Point(3, 3);
            pnMainContent.Name = "pnMainContent";
            pnMainContent.Size = new Size(675, 479);
            pnMainContent.TabIndex = 0;
            // 
            // AllOnGoingTasksUserControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnMainContent);
            Name = "AllOnGoingTasksUserControl";
            Size = new Size(681, 485);
            ParentChanged += AllOnGoingTasksUserControl_ParentChanged;
            ResumeLayout(false);
        }

        #endregion

        private Panel pnMainContent;
    }
}
