namespace Quan_ly_ban_xe_may_2025
{
    partial class frmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            panel1 = new Panel();
            linklbDangky = new LinkLabel();
            linklbQuenMK = new LinkLabel();
            btnDangnhap = new Button();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtMatkhau = new TextBox();
            txtTaikhoan = new TextBox();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(linklbDangky);
            panel1.Controls.Add(linklbQuenMK);
            panel1.Controls.Add(btnDangnhap);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtMatkhau);
            panel1.Controls.Add(txtTaikhoan);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 400);
            panel1.TabIndex = 1;
            // 
            // linklbDangky
            // 
            linklbDangky.AutoSize = true;
            linklbDangky.Location = new Point(515, 353);
            linklbDangky.Name = "linklbDangky";
            linklbDangky.Size = new Size(63, 20);
            linklbDangky.TabIndex = 7;
            linklbDangky.TabStop = true;
            linklbDangky.Text = "Đăng ký";
            linklbDangky.Visible = false;
            linklbDangky.LinkClicked += linklbDangky_LinkClicked;
            // 
            // linklbQuenMK
            // 
            linklbQuenMK.AutoSize = true;
            linklbQuenMK.Location = new Point(615, 240);
            linklbQuenMK.Name = "linklbQuenMK";
            linklbQuenMK.Size = new Size(116, 20);
            linklbQuenMK.TabIndex = 6;
            linklbQuenMK.TabStop = true;
            linklbQuenMK.Text = "Quên mật khẩu?";
            linklbQuenMK.LinkClicked += linklbQuenMK_LinkClicked;
            // 
            // btnDangnhap
            // 
            btnDangnhap.Location = new Point(468, 287);
            btnDangnhap.Margin = new Padding(4);
            btnDangnhap.Name = "btnDangnhap";
            btnDangnhap.Size = new Size(150, 62);
            btnDangnhap.TabIndex = 3;
            btnDangnhap.Text = "Đăng nhập";
            btnDangnhap.UseVisualStyleBackColor = true;
            btnDangnhap.Click += btnDangnhap_Click;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(445, 69);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(213, 46);
            label3.TabIndex = 5;
            label3.Text = "ĐĂNG NHẬP";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(351, 212);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 4;
            label2.Text = "Mật khẩu";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(351, 168);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(71, 20);
            label1.TabIndex = 3;
            label1.Text = "Tài khoản";
            // 
            // txtMatkhau
            // 
            txtMatkhau.BackColor = Color.White;
            txtMatkhau.Location = new Point(445, 209);
            txtMatkhau.Margin = new Padding(4);
            txtMatkhau.Name = "txtMatkhau";
            txtMatkhau.Size = new Size(286, 27);
            txtMatkhau.TabIndex = 2;
            txtMatkhau.UseSystemPasswordChar = true;
            // 
            // txtTaikhoan
            // 
            txtTaikhoan.Location = new Point(445, 165);
            txtTaikhoan.Margin = new Padding(4);
            txtTaikhoan.Name = "txtTaikhoan";
            txtTaikhoan.Size = new Size(286, 27);
            txtTaikhoan.TabIndex = 1;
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
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 400);
            Controls.Add(panel1);
            Margin = new Padding(4);
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QUẢN LÝ BÁN XE MÁY 2025";
            FormClosing += frmLogin_FormClosing;
            Load += frmLogin_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnDangnhap;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtMatkhau;
        private TextBox txtTaikhoan;
        private Panel panel2;
        private PictureBox pictureBox1;
        private LinkLabel linklbQuenMK;
        private LinkLabel linklbDangky;
    }
}
