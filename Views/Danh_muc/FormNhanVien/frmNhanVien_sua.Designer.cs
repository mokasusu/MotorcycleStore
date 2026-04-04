namespace Quan_ly_ban_xe_may_2025.FormNhanVien
{
    partial class frmNhanVien_sua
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNhanVien_sua));
            panel1 = new Panel();
            label1 = new Label();
            btnHuy = new Button();
            btnLuu = new Button();
            dateTimePicker = new DateTimePicker();
            txtDienThoai = new TextBox();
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
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 0, 0);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1376, 130);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 27.8571434F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(437, 21);
            label1.Name = "label1";
            label1.Size = new Size(333, 54);
            label1.TabIndex = 0;
            label1.Text = "Sửa nhân viên";
            // 
            // btnHuy
            // 
            btnHuy.Font = new Font("Microsoft Sans Serif", 9.857143F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuy.Image = (Image)resources.GetObject("btnHuy.Image");
            btnHuy.Location = new Point(709, 774);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(131, 133);
            btnHuy.TabIndex = 44;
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
            btnLuu.Location = new Point(552, 774);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(131, 133);
            btnLuu.TabIndex = 43;
            btnLuu.Text = "Lưu";
            btnLuu.TextAlign = ContentAlignment.BottomCenter;
            btnLuu.TextImageRelation = TextImageRelation.ImageAboveText;
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // dateTimePicker
            // 
            dateTimePicker.Format = DateTimePickerFormat.Custom;
            dateTimePicker.Location = new Point(97, 576);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(250, 27);
            dateTimePicker.TabIndex = 79;
            // 
            // txtDienThoai
            // 
            txtDienThoai.Location = new Point(97, 699);
            txtDienThoai.MaxLength = 10;
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(399, 27);
            txtDienThoai.TabIndex = 80;
            // 
            // cbMaCV
            // 
            cbMaCV.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMaCV.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbMaCV.FormattingEnabled = true;
            cbMaCV.Location = new Point(881, 461);
            cbMaCV.Name = "cbMaCV";
            cbMaCV.Size = new Size(399, 33);
            cbMaCV.TabIndex = 82;
            cbMaCV.SelectedIndexChanged += cbMaCV_SelectedIndexChanged;
            // 
            // cbGioiTinh
            // 
            cbGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cbGioiTinh.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbGioiTinh.FormattingEnabled = true;
            cbGioiTinh.Items.AddRange(new object[] { "Nữ", "Nam" });
            cbGioiTinh.Location = new Point(97, 461);
            cbGioiTinh.Name = "cbGioiTinh";
            cbGioiTinh.Size = new Size(180, 33);
            cbGioiTinh.TabIndex = 78;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(881, 663);
            label10.Name = "label10";
            label10.Size = new Size(51, 20);
            label10.TabIndex = 77;
            label10.Text = "Lương";
            // 
            // txtLuong
            // 
            txtLuong.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLuong.Location = new Point(881, 696);
            txtLuong.Name = "txtLuong";
            txtLuong.ReadOnly = true;
            txtLuong.Size = new Size(399, 30);
            txtLuong.TabIndex = 76;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(881, 540);
            label9.Name = "label9";
            label9.Size = new Size(99, 20);
            label9.TabIndex = 75;
            label9.Text = "Tên công việc";
            // 
            // txtTenCV
            // 
            txtTenCV.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenCV.Location = new Point(881, 573);
            txtTenCV.Name = "txtTenCV";
            txtTenCV.ReadOnly = true;
            txtTenCV.Size = new Size(399, 30);
            txtTenCV.TabIndex = 74;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(881, 428);
            label8.Name = "label8";
            label8.Size = new Size(97, 20);
            label8.TabIndex = 73;
            label8.Text = "Mã công việc";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(881, 211);
            label7.Name = "label7";
            label7.Size = new Size(55, 20);
            label7.TabIndex = 72;
            label7.Text = "Địa chỉ";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDiaChi.Location = new Point(881, 244);
            txtDiaChi.Multiline = true;
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(399, 161);
            txtDiaChi.TabIndex = 81;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(97, 663);
            label6.Name = "label6";
            label6.Size = new Size(97, 20);
            label6.TabIndex = 71;
            label6.Text = "Số điện thoại";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(97, 531);
            label5.Name = "label5";
            label5.Size = new Size(74, 20);
            label5.TabIndex = 70;
            label5.Text = "Ngày sinh";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(97, 428);
            label4.Name = "label4";
            label4.Size = new Size(65, 20);
            label4.TabIndex = 69;
            label4.Text = "Giới tính";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(97, 322);
            label3.Name = "label3";
            label3.Size = new Size(99, 20);
            label3.TabIndex = 68;
            label3.Text = "Tên nhân viên";
            // 
            // txtTenNV
            // 
            txtTenNV.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenNV.Location = new Point(97, 355);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.Size = new Size(399, 30);
            txtTenNV.TabIndex = 67;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(97, 211);
            label2.Name = "label2";
            label2.Size = new Size(97, 20);
            label2.TabIndex = 66;
            label2.Text = "Mã nhân viên";
            // 
            // txtMaNV
            // 
            txtMaNV.Enabled = false;
            txtMaNV.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaNV.Location = new Point(97, 244);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new Size(399, 30);
            txtMaNV.TabIndex = 65;
            // 
            // frmNhanVien_sua
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1376, 936);
            Controls.Add(dateTimePicker);
            Controls.Add(txtDienThoai);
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
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(panel1);
            Name = "frmNhanVien_sua";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sửa nhân viên";
            Load += frmNhanVien_sua_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button btnHuy;
        private Button btnLuu;
        private DateTimePicker dateTimePicker;
        private TextBox txtDienThoai;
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
    }
}