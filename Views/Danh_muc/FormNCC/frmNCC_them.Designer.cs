namespace Quan_ly_ban_xe_may_2025.FormNCC
{
    partial class frmNCC_them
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNCC_them));
            txtSDT = new TextBox();
            btnHuy = new Button();
            btnLuu = new Button();
            label5 = new Label();
            label4 = new Label();
            txtDiaChi = new TextBox();
            label3 = new Label();
            txtTenNcc = new TextBox();
            label2 = new Label();
            txtMaNcc = new TextBox();
            panel1 = new Panel();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(530, 330);
            txtSDT.MaxLength = 10;
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(257, 27);
            txtSDT.TabIndex = 74;
            txtSDT.KeyPress += txtSDT_KeyPress_1;
            // 
            // btnHuy
            // 
            btnHuy.Font = new Font("Microsoft Sans Serif", 9.857143F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuy.Image = (Image)resources.GetObject("btnHuy.Image");
            btnHuy.Location = new Point(430, 410);
            btnHuy.Margin = new Padding(2);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(87, 89);
            btnHuy.TabIndex = 78;
            btnHuy.Text = "Hủy bỏ";
            btnHuy.TextAlign = ContentAlignment.BottomCenter;
            btnHuy.TextImageRelation = TextImageRelation.ImageAboveText;
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click_1;
            // 
            // btnLuu
            // 
            btnLuu.Font = new Font("Microsoft Sans Serif", 9.857143F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLuu.Image = (Image)resources.GetObject("btnLuu.Image");
            btnLuu.Location = new Point(325, 410);
            btnLuu.Margin = new Padding(2);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(87, 89);
            btnLuu.TabIndex = 77;
            btnLuu.Text = "Lưu";
            btnLuu.TextAlign = ContentAlignment.BottomCenter;
            btnLuu.TextImageRelation = TextImageRelation.ImageAboveText;
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click_1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(530, 300);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(97, 20);
            label5.TabIndex = 76;
            label5.Text = "Số điện thoại";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(530, 160);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(55, 20);
            label4.TabIndex = 75;
            label4.Text = "Địa chỉ";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDiaChi.Location = new Point(530, 182);
            txtDiaChi.Margin = new Padding(2);
            txtDiaChi.Multiline = true;
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(257, 95);
            txtDiaChi.TabIndex = 73;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(52, 300);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(124, 20);
            label3.TabIndex = 72;
            label3.Text = "Tên nhà cung cấp";
            // 
            // txtTenNcc
            // 
            txtTenNcc.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenNcc.Location = new Point(51, 326);
            txtTenNcc.Margin = new Padding(2);
            txtTenNcc.Name = "txtTenNcc";
            txtTenNcc.Size = new Size(257, 30);
            txtTenNcc.TabIndex = 71;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(51, 160);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(122, 20);
            label2.TabIndex = 70;
            label2.Text = "Mã nhà cung cấp";
            // 
            // txtMaNcc
            // 
            txtMaNcc.Enabled = false;
            txtMaNcc.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaNcc.Location = new Point(52, 182);
            txtMaNcc.Margin = new Padding(2);
            txtMaNcc.Name = "txtMaNcc";
            txtMaNcc.Size = new Size(257, 30);
            txtMaNcc.TabIndex = 69;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 0, 0);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(911, 80);
            panel1.TabIndex = 68;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(271, 25);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(334, 39);
            label1.TabIndex = 0;
            label1.Text = "Thêm nhà cung cấp";
            // 
            // frmNCC_them
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(911, 526);
            Controls.Add(txtSDT);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtDiaChi);
            Controls.Add(label3);
            Controls.Add(txtTenNcc);
            Controls.Add(label2);
            Controls.Add(txtMaNcc);
            Controls.Add(panel1);
            Margin = new Padding(2);
            Name = "frmNCC_them";
            Text = "Thêm nhà cung cấp";
            Load += frmNCC_them_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSDT;
        private Button btnHuy;
        private Button btnLuu;
        private Label label5;
        private Label label4;
        private TextBox txtDiaChi;
        private Label label3;
        private TextBox txtTenNcc;
        private Label label2;
        private TextBox txtMaNcc;
        private Panel panel1;
        private Label label1;
    }
}