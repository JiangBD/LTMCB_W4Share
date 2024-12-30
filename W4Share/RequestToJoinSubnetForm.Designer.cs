namespace W4Share
{
    partial class RequestToJoinSubnetForm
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
            label1 = new Label();
            label2 = new Label();
            tbNumber1 = new TextBox();
            label3 = new Label();
            label4 = new Label();
            tbNumber2 = new TextBox();
            label5 = new Label();
            tbNumber3 = new TextBox();
            tbNumber4 = new TextBox();
            tbPort = new TextBox();
            btRequest = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(50, 50);
            label1.Name = "label1";
            label1.Size = new Size(153, 28);
            label1.TabIndex = 0;
            label1.Text = "Địa chỉ IP server:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(151, 89);
            label2.Name = "label2";
            label2.Size = new Size(52, 28);
            label2.TabIndex = 1;
            label2.Text = "Port:";
            // 
            // tbNumber1
            // 
            tbNumber1.Location = new Point(209, 47);
            tbNumber1.MaxLength = 3;
            tbNumber1.Name = "tbNumber1";
            tbNumber1.Size = new Size(59, 31);
            tbNumber1.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(274, 53);
            label3.Name = "label3";
            label3.Size = new Size(16, 25);
            label3.TabIndex = 3;
            label3.Text = ".";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(361, 53);
            label4.Name = "label4";
            label4.Size = new Size(16, 25);
            label4.TabIndex = 5;
            label4.Text = ".";
            // 
            // tbNumber2
            // 
            tbNumber2.Location = new Point(296, 47);
            tbNumber2.MaxLength = 3;
            tbNumber2.Name = "tbNumber2";
            tbNumber2.Size = new Size(59, 31);
            tbNumber2.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(448, 53);
            label5.Name = "label5";
            label5.Size = new Size(16, 25);
            label5.TabIndex = 7;
            label5.Text = ".";
            // 
            // tbNumber3
            // 
            tbNumber3.Location = new Point(383, 47);
            tbNumber3.MaxLength = 3;
            tbNumber3.Name = "tbNumber3";
            tbNumber3.Size = new Size(59, 31);
            tbNumber3.TabIndex = 6;
            // 
            // tbNumber4
            // 
            tbNumber4.Location = new Point(470, 47);
            tbNumber4.MaxLength = 3;
            tbNumber4.Name = "tbNumber4";
            tbNumber4.Size = new Size(59, 31);
            tbNumber4.TabIndex = 8;
            // 
            // tbPort
            // 
            tbPort.Location = new Point(209, 89);
            tbPort.MaxLength = 5;
            tbPort.Name = "tbPort";
            tbPort.Size = new Size(81, 31);
            tbPort.TabIndex = 9;
            // 
            // btRequest
            // 
            btRequest.Location = new Point(151, 135);
            btRequest.Name = "btRequest";
            btRequest.Size = new Size(139, 34);
            btRequest.TabIndex = 10;
            btRequest.Text = "Gửi Yêu Cầu";
            btRequest.UseVisualStyleBackColor = true;
            btRequest.Click += btRequest_Click;
            // 
            // RequestToJoinSubnetForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(616, 227);
            Controls.Add(btRequest);
            Controls.Add(tbPort);
            Controls.Add(tbNumber4);
            Controls.Add(label5);
            Controls.Add(tbNumber3);
            Controls.Add(label4);
            Controls.Add(tbNumber2);
            Controls.Add(label3);
            Controls.Add(tbNumber1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "RequestToJoinSubnetForm";
            Text = "Xin Tham Gia Mạng Nhóm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox tbNumber1;
        private Label label3;
        private Label label4;
        private TextBox tbNumber2;
        private Label label5;
        private TextBox tbNumber3;
        private TextBox tbNumber4;
        private TextBox tbPort;
        private Button btRequest;
    }
}