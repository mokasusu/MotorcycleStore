namespace Quan_ly_ban_xe_may_2025.FormNhanVien
{
    partial class frmNhanVien_them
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNhanVien_them));
            btnHuy = new Button();
            btnLuu = new Button();
            cbMaCV = new ComboBox();
            cbGioiTinh = new ComboBox();
            label10 = new Label();
            txtLuong = new TextBox();
            label9 = new Label();
            txtTenCV = new TextBox();
            label8 = new Label();
            label7 = new Label();
            txtDiaChi = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            txtTenNV = new TextBox();
            label2 = new Label();
            txtMaNV = new TextBox();
            panel1 = new Panel();
            label1 = new Label();
            txtDienThoai = new TextBox();
            dateTimePicker = new DateTimePicker();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnHuy
            // 
            btnHuy.Font = new Font("Microsoft Sans Serif", 9.857143F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuy.Image = (Image)resources.GetObject("btnHuy.Image");
            btnHuy.Location = new Point(709, 789);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(131, 133);
            btnHuy.TabIndex = 65;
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
            btnLuu.Location = new Point(552, 789);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(131, 133);
            btnLuu.TabIndex = 64;
            btnLuu.Text = "Lưu";
            btnLuu.TextAlign = ContentAlignment.BottomCenter;
            btnLuu.TextImageRelation = TextImageRelation.ImageAboveText;
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // cbMaCV
            // 
            cbMaCV.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMaCV.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbMaCV.FormattingEnabled = true;
            cbMaCV.Location = new Point(881, 475);
            cbMaCV.Name = "cbMaCV";
            cbMaCV.Size = new Size(399, 33);
            cbMaCV.TabIndex = 64;
            cbMaCV.SelectedIndexChanged += cbMaCV_SelectedIndexChanged;
            // 
            // cbGioiTinh
            // 
            cbGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cbGioiTinh.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbGioiTinh.FormattingEnabled = true;
            cbGioiTinh.Items.AddRange(new object[] { "Nữ", "Nam" });
            cbGioiTinh.Location = new Point(97, 475);
            cbGioiTinh.Name = "cbGioiTinh";
            cbGioiTinh.Size = new Size(180, 33);
            cbGioiTinh.TabIndex = 60;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(881, 677);
            label10.Name = "label10";
            label10.Size = new Size(51, 20);
            label10.TabIndex = 59;
            label10.Text = "Lương";
            // 
            // txtLuong
            // 
            txtLuong.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLuong.Location = new Point(881, 710);
            txtLuong.Name = "txtLuong";
            txtLuong.ReadOnly = true;
            txtLuong.Size = new Size(399, 30);
            txtLuong.TabIndex = 58;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(881, 554);
            label9.Name = "label9";
            label9.Size = new Size(99, 20);
            label9.TabIndex = 57;
            label9.Text = "Tên công việc";
            // 
            // txtTenCV
            // 
            txtTenCV.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenCV.Location = new Point(881, 587);
            txtTenCV.Name = "txtTenCV";
            txtTenCV.ReadOnly = true;
            txtTenCV.Size = new Size(399, 30);
            txtTenCV.TabIndex = 56;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(881, 442);
            label8.Name = "label8";
            label8.Size = new Size(97, 20);
            label8.TabIndex = 55;
            label8.Text = "Mã công việc";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(881, 225);
            label7.Name = "label7";
            label7.Size = new Size(55, 20);
            label7.TabIndex = 54;
            label7.Text = "Địa chỉ";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDiaChi.Location = new Point(881, 258);
            txtDiaChi.Multiline = true;
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(399, 161);
            txtDiaChi.TabIndex = 63;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(97, 677);
            label6.Name = "label6";
            label6.Size = new Size(97, 20);
            label6.TabIndex = 52;
            label6.Text = "Số điện thoại";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(97, 545);
            label5.Name = "label5";
            label5.Size = new Size(74, 20);
            label5.TabIndex = 51;
            label5.Text = "Ngày sinh";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(97, 442);
            label4.Name = "label4";
            label4.Size = new Size(65, 20);
            label4.TabIndex = 50;
            label4.Text = "Giới tính";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(97, 336);
            label3.Name = "label3";
            label3.Size = new Size(99, 20);
            label3.TabIndex = 49;
            label3.Text = "Tên nhân viên";
            // 
            // txtTenNV
            // 
            txtTenNV.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenNV.Location = new Point(97, 369);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.Size = new Size(399, 30);
            txtTenNV.TabIndex = 48;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(97, 225);
            label2.Name = "label2";
            label2.Size = new Size(97, 20);
            label2.TabIndex = 47;
            label2.Text = "Mã nhân viên";
            // 
            // txtMaNV
            // 
            txtMaNV.Enabled = false;
            txtMaNV.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaNV.Location = new Point(97, 258);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new Size(399, 30);
            txtMaNV.TabIndex = 46;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 0, 0);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1376, 130);
            panel1.TabIndex = 45;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 27.8571434F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(437, 21);
            label1.Name = "label1";
            label1.Size = new Size(371, 54);
            label1.TabIndex = 0;
            label1.Text = "Thêm nhân viên";
            // 
            // txtDienThoai
            // 
            txtDienThoai.Location = new Point(97, 713);
            txtDienThoai.MaxLength = 10;
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(399, 27);
            txtDienThoai.TabIndex = 62;
            txtDienThoai.TextChanged += txtDienThoai_TextChanged;
            txtDienThoai.KeyPress += txtDienThoai_KeyPress;
            // 
            // dateTimePicker
            // 
            dateTimePicker.Format = DateTimePickerFormat.Custom;
            dateTimePicker.Location = new Point(97, 590);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(250, 27);
            dateTimePicker.TabIndex = 61;
            // 
            // frmNhanVien_them
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1376, 936);
            Controls.Add(dateTimePicker);
            Controls.Add(txtDienThoai);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(cbMaCV);
            Controls.Add(cbGioiTinh);
            Controls.Add(label10);
            Controls.Add(txtLuong);
            Controls.Add(label9);
            Controls.Add(txtTenCV);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(txtDiaChi);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtTenNV);
            Controls.Add(label2);
            Controls.Add(txtMaNV);
            Controls.Add(panel1);
            Name = "frmNhanVien_them";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thêm nhân viên";
            Load += frmNhanVien_them_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnHuy;
        private Button btnLuu;
        private ComboBox cbMaCV;
        private ComboBox cbGioiTinh;
        private Label label10;
        private TextBox txtLuong;
        private Label label9;
        private TextBox txtTenCV;
        private Label label8;
        private Label label7;
        private TextBox txtDiaChi;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox txtTenNV;
        private Label label2;
        private TextBox txtMaNV;
        private Panel panel1;
        private Label label1;
        private TextBox txtMa;
        private TextBox textBox8;
        private TextBox txtDienThoai;
        private DateTimePicker dateTimePicker;
    }
}