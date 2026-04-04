namespace Quan_ly_ban_xe_may_2025.Views
{
    partial class frmDMK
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
            txtMKCu = new TextBox();
            txtMKMoi1 = new TextBox();
            txtMKMoi2 = new TextBox();
            btnDMK = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            SuspendLayout();
            // 
            // txtMKCu
            // 
            txtMKCu.Location = new Point(162, 82);
            txtMKCu.Name = "txtMKCu";
            txtMKCu.Size = new Size(233, 27);
            txtMKCu.TabIndex = 0;
            // 
            // txtMKMoi1
            // 
            txtMKMoi1.Location = new Point(162, 135);
            txtMKMoi1.Name = "txtMKMoi1";
            txtMKMoi1.Size = new Size(233, 27);
            txtMKMoi1.TabIndex = 1;
            txtMKMoi1.UseSystemPasswordChar = true;
            // 
            // txtMKMoi2
            // 
            txtMKMoi2.Location = new Point(162, 188);
            txtMKMoi2.Name = "txtMKMoi2";
            txtMKMoi2.Size = new Size(233, 27);
            txtMKMoi2.TabIndex = 2;
            txtMKMoi2.UseSystemPasswordChar = true;
            // 
            // btnDMK
            // 
            btnDMK.Location = new Point(151, 241);
            btnDMK.Name = "btnDMK";
            btnDMK.Size = new Size(132, 29);
            btnDMK.TabIndex = 3;
            btnDMK.Text = "Đổi mật khẩu";
            btnDMK.UseVisualStyleBackColor = true;
            btnDMK.Click += btnDMK_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(47, 85);
            label1.Name = "label1";
            label1.Size = new Size(89, 20);
            label1.TabIndex = 4;
            label1.Text = "Mật khẩu cũ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 138);
            label2.Name = "label2";
            label2.Size = new Size(100, 20);
            label2.TabIndex = 5;
            label2.Text = "Mật khẩu mới";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(47, 191);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 6;
            label3.Text = "Nhập lại";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 16F);
            label4.Location = new Point(126, 28);
            label4.Name = "label4";
            label4.Size = new Size(176, 37);
            label4.TabIndex = 7;
            label4.Text = "Đổi mật khẩu";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Red;
            label5.Location = new Point(162, 112);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 8;
            label5.Text = "label5";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.Red;
            label6.Location = new Point(162, 165);
            label6.Name = "label6";
            label6.Size = new Size(50, 20);
            label6.TabIndex = 9;
            label6.Text = "label6";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.Red;
            label7.Location = new Point(162, 218);
            label7.Name = "label7";
            label7.Size = new Size(50, 20);
            label7.TabIndex = 10;
            label7.Text = "label7";
            // 
            // frmDMK
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(443, 330);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnDMK);
            Controls.Add(txtMKMoi2);
            Controls.Add(txtMKMoi1);
            Controls.Add(txtMKCu);
            Name = "frmDMK";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đổi mật khẩu";
            Load += frmDMK_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMKCu;
        private TextBox txtMKMoi1;
        private TextBox txtMKMoi2;
        private Button btnDMK;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}