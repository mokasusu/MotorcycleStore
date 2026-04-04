namespace Quan_ly_ban_xe_may_2025.Views.FormDangNhap
{
    partial class frmQuenMK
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuenMK));
            panel1 = new Panel();
            lblMatkhau = new Label();
            btnDangnhap = new Button();
            label3 = new Label();
            label1 = new Label();
            txtEmail = new TextBox();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(lblMatkhau);
            panel1.Controls.Add(btnDangnhap);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 400);
            panel1.TabIndex = 2;
            // 
            // lblMatkhau
            // 
            lblMatkhau.AutoSize = true;
            lblMatkhau.Location = new Point(351, 238);
            lblMatkhau.Margin = new Padding(4, 0, 4, 0);
            lblMatkhau.Name = "lblMatkhau";
            lblMatkhau.Size = new Size(70, 20);
            lblMatkhau.TabIndex = 6;
            lblMatkhau.Text = "Mật khẩu";
            // 
            // btnDangnhap
            // 
            btnDangnhap.Location = new Point(473, 291);
            btnDangnhap.Margin = new Padding(4);
            btnDangnhap.Name = "btnDangnhap";
            btnDangnhap.Size = new Size(150, 62);
            btnDangnhap.TabIndex = 3;
            btnDangnhap.Text = "Lấy lại";
            btnDangnhap.UseVisualStyleBackColor = true;
            btnDangnhap.Click += btnDangnhap_Click;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(412, 54);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(289, 46);
            label3.TabIndex = 5;
            label3.Text = "QUÊN MẬT KHẨU";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(351, 154);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(46, 20);
            label1.TabIndex = 3;
            label1.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(445, 151);
            txtEmail.Margin = new Padding(4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(286, 27);
            txtEmail.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.Controls.Add(pictureBox1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(4);
            panel2.Name = "panel2";
            panel2.Size = new Size(300, 400);
            panel2.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(74, 124);
            pictureBox1.Margin = new Padding(4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(152, 152);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // frmQuenMK
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 400);
            Controls.Add(panel1);
            Name = "frmQuenMK";
            Text = "frmQuenMK";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblMatkhau;
        private Button btnDangnhap;
        private Label label3;
        private Label label1;
        private TextBox txtEmail;
        private Panel panel2;
        private PictureBox pictureBox1;
    }
}