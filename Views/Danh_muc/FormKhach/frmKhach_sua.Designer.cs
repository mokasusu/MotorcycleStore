namespace Quan_ly_ban_xe_may_2025.FormKhach
{
    partial class frmKhach_sua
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmKhach_sua));
            btnHuy = new Button();
            btnLuu = new Button();
            label5 = new Label();
            label4 = new Label();
            txtDiaChi = new TextBox();
            label3 = new Label();
            txtTen = new TextBox();
            label2 = new Label();
            txtMa = new TextBox();
            panel1 = new Panel();
            label1 = new Label();
            txtSDT = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnHuy
            // 
            btnHuy.Font = new Font("Microsoft Sans Serif", 9.857143F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuy.Image = (Image)resources.GetObject("btnHuy.Image");
            btnHuy.Location = new Point(525, 578);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(131, 133);
            btnHuy.TabIndex = 89;
            btnHuy.Text = "Hủy bỏ";
            btnHuy.TextAlign = ContentAlignment.BottomCenter;
            btnHuy.TextImageRelation = TextImageRelation.ImageAboveText;
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnLuu
            // 
            btnLuu.Font = new Font("Microsoft Sans Serif", 9.857143F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLuu.Image = (Image)resources.GetObject("btnLuu.Image");
            btnLuu.Location = new Point(368, 578);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(131, 133);
            btnLuu.TabIndex = 88;
            btnLuu.Text = "Lưu";
            btnLuu.TextAlign = ContentAlignment.BottomCenter;
            btnLuu.TextImageRelation = TextImageRelation.ImageAboveText;
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(573, 431);
            label5.Name = "label5";
            label5.Size = new Size(97, 20);
            label5.TabIndex = 86;
            label5.Text = "Số điện thoại";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(573, 220);
            label4.Name = "label4";
            label4.Size = new Size(55, 20);
            label4.TabIndex = 85;
            label4.Text = "Địa chỉ";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDiaChi.Location = new Point(573, 253);
            txtDiaChi.Multiline = true;
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(384, 141);
            txtDiaChi.TabIndex = 84;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(78, 431);
            label3.Name = "label3";
            label3.Size = new Size(111, 20);
            label3.TabIndex = 83;
            label3.Text = "Tên khách hàng";
            // 
            // txtTen
            // 
            txtTen.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTen.Location = new Point(76, 469);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(333, 30);
            txtTen.TabIndex = 82;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(76, 220);
            label2.Name = "label2";
            label2.Size = new Size(109, 20);
            label2.TabIndex = 81;
            label2.Text = "Mã khách hàng";
            // 
            // txtMa
            // 
            txtMa.Enabled = false;
            txtMa.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMa.Location = new Point(78, 253);
            txtMa.Name = "txtMa";
            txtMa.Size = new Size(331, 30);
            txtMa.TabIndex = 80;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 0, 0);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1089, 120);
            panel1.TabIndex = 79;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(421, 38);
            label1.Name = "label1";
            label1.Size = new Size(277, 39);
            label1.TabIndex = 0;
            label1.Text = "Sửa khách hàng";
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(573, 473);
            txtSDT.MaxLength = 10;
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(384, 27);
            txtSDT.TabIndex = 90;
            txtSDT.KeyPress += txtSDT_KeyPress;
            // 
            // frmKhach_sua
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1089, 736);
            Controls.Add(txtSDT);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtDiaChi);
            Controls.Add(label3);
            Controls.Add(txtTen);
            Controls.Add(label2);
            Controls.Add(txtMa);
            Controls.Add(panel1);
            Name = "frmKhach_sua";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sửa khách hàng";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnHuy;
        private Button btnLuu;
        private Label label5;
        private Label label4;
        private TextBox txtDiaChi;
        private Label label3;
        private TextBox txtTen;
        private Label label2;
        private TextBox txtMa;
        private Panel panel1;
        private Label label1;
        private TextBox txtSDT;
    }
}