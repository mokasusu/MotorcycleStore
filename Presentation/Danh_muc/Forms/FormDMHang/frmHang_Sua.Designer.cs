namespace Quan_ly_ban_xe_may_2025.Views.FormDMHang
{
    partial class frmHang_Sua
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHang_Sua));
            cbMaNuocSX = new ComboBox();
            cbMaPhanh = new ComboBox();
            cbMaMau = new ComboBox();
            cbMaLoai = new ComboBox();
            btnHuy = new Button();
            btnLuu = new Button();
            btnOpen = new Button();
            label19 = new Label();
            pictureBox1 = new PictureBox();
            label18 = new Label();
            txtThoiGianBaoHanh = new TextBox();
            label17 = new Label();
            txtSoLuong = new TextBox();
            label16 = new Label();
            txtDonGiaBan = new TextBox();
            label15 = new Label();
            txtDonGiaNhap = new TextBox();
            label14 = new Label();
            txtPhanKhoi = new TextBox();
            label13 = new Label();
            txtDungTichXang = new TextBox();
            label12 = new Label();
            txtNamSX = new TextBox();
            label11 = new Label();
            txtTenNuocSX = new TextBox();
            label10 = new Label();
            txtTenPhanh = new TextBox();
            label9 = new Label();
            txtTenMau = new TextBox();
            label8 = new Label();
            txtTenLoai = new TextBox();
            label7 = new Label();
            txtTenHang = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtMaHang = new TextBox();
            panel1 = new Panel();
            label1 = new Label();
            label20 = new Label();
            txtHangSX = new TextBox();
            cbMaHangSX = new ComboBox();
            label21 = new Label();
            cbMaNCC = new ComboBox();
            label22 = new Label();
            label23 = new Label();
            txtNhaCungCap = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // cbMaNuocSX
            // 
            cbMaNuocSX.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMaNuocSX.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbMaNuocSX.FormattingEnabled = true;
            cbMaNuocSX.Location = new Point(45, 542);
            cbMaNuocSX.Margin = new Padding(2);
            cbMaNuocSX.Name = "cbMaNuocSX";
            cbMaNuocSX.Size = new Size(165, 35);
            cbMaNuocSX.TabIndex = 111;
            cbMaNuocSX.SelectedIndexChanged += cbMaNuocSX_SelectedIndexChanged;
            // 
            // cbMaPhanh
            // 
            cbMaPhanh.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMaPhanh.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbMaPhanh.FormattingEnabled = true;
            cbMaPhanh.Location = new Point(45, 459);
            cbMaPhanh.Margin = new Padding(2);
            cbMaPhanh.Name = "cbMaPhanh";
            cbMaPhanh.Size = new Size(165, 35);
            cbMaPhanh.TabIndex = 110;
            cbMaPhanh.SelectedIndexChanged += cbMaPhanh_SelectedIndexChanged;
            // 
            // cbMaMau
            // 
            cbMaMau.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMaMau.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbMaMau.FormattingEnabled = true;
            cbMaMau.Location = new Point(45, 382);
            cbMaMau.Margin = new Padding(2);
            cbMaMau.Name = "cbMaMau";
            cbMaMau.Size = new Size(165, 35);
            cbMaMau.TabIndex = 109;
            cbMaMau.SelectedIndexChanged += cbMaMau_SelectedIndexChanged;
            // 
            // cbMaLoai
            // 
            cbMaLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMaLoai.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbMaLoai.FormattingEnabled = true;
            cbMaLoai.Location = new Point(45, 301);
            cbMaLoai.Margin = new Padding(2);
            cbMaLoai.Name = "cbMaLoai";
            cbMaLoai.Size = new Size(165, 35);
            cbMaLoai.TabIndex = 108;
            cbMaLoai.SelectedIndexChanged += cbMaLoai_SelectedIndexChanged;
            // 
            // btnHuy
            // 
            btnHuy.Font = new Font("Microsoft Sans Serif", 9.857143F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuy.Image = (Image)resources.GetObject("btnHuy.Image");
            btnHuy.Location = new Point(754, 571);
            btnHuy.Margin = new Padding(2);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(98, 96);
            btnHuy.TabIndex = 107;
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
            btnLuu.Location = new Point(614, 571);
            btnLuu.Margin = new Padding(2);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(98, 96);
            btnLuu.TabIndex = 106;
            btnLuu.Text = "Lưu";
            btnLuu.TextAlign = ContentAlignment.BottomCenter;
            btnLuu.TextImageRelation = TextImageRelation.ImageAboveText;
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnOpen
            // 
            btnOpen.Location = new Point(766, 458);
            btnOpen.Margin = new Padding(2);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(61, 27);
            btnOpen.TabIndex = 105;
            btnOpen.Text = "Open";
            btnOpen.UseVisualStyleBackColor = true;
            btnOpen.Click += btnOpen_Click;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(766, 279);
            label19.Margin = new Padding(2, 0, 2, 0);
            label19.Name = "label19";
            label19.Size = new Size(54, 20);
            label19.TabIndex = 104;
            label19.Text = "Ảnh xe";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.Window;
            pictureBox1.Location = new Point(767, 301);
            pictureBox1.Margin = new Padding(2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(167, 153);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 103;
            pictureBox1.TabStop = false;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(766, 198);
            label18.Margin = new Padding(2, 0, 2, 0);
            label18.Name = "label18";
            label18.Size = new Size(189, 20);
            label18.TabIndex = 102;
            label18.Text = "Thời gian bảo hành (tháng)";
            // 
            // txtThoiGianBaoHanh
            // 
            txtThoiGianBaoHanh.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtThoiGianBaoHanh.Location = new Point(766, 220);
            txtThoiGianBaoHanh.Margin = new Padding(2);
            txtThoiGianBaoHanh.Name = "txtThoiGianBaoHanh";
            txtThoiGianBaoHanh.Size = new Size(148, 35);
            txtThoiGianBaoHanh.TabIndex = 101;
            txtThoiGianBaoHanh.KeyPress += txtThoiGianBaoHanh_KeyPress;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(766, 116);
            label17.Margin = new Padding(2, 0, 2, 0);
            label17.Name = "label17";
            label17.Size = new Size(69, 20);
            label17.TabIndex = 100;
            label17.Text = "Số lượng";
            // 
            // txtSoLuong
            // 
            txtSoLuong.Enabled = false;
            txtSoLuong.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSoLuong.Location = new Point(766, 138);
            txtSoLuong.Margin = new Padding(2);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(148, 35);
            txtSoLuong.TabIndex = 99;
            txtSoLuong.KeyPress += txtSoLuong_KeyPress;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(553, 439);
            label16.Margin = new Padding(2, 0, 2, 0);
            label16.Name = "label16";
            label16.Size = new Size(60, 20);
            label16.TabIndex = 98;
            label16.Text = "Giá bán";
            // 
            // txtDonGiaBan
            // 
            txtDonGiaBan.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDonGiaBan.Location = new Point(553, 461);
            txtDonGiaBan.Margin = new Padding(2);
            txtDonGiaBan.Name = "txtDonGiaBan";
            txtDonGiaBan.Size = new Size(148, 35);
            txtDonGiaBan.TabIndex = 97;
            txtDonGiaBan.KeyPress += txtDonGiaBan_KeyPress;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(553, 356);
            label15.Margin = new Padding(2, 0, 2, 0);
            label15.Name = "label15";
            label15.Size = new Size(68, 20);
            label15.TabIndex = 96;
            label15.Text = "Giá nhập";
            // 
            // txtDonGiaNhap
            // 
            txtDonGiaNhap.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDonGiaNhap.Location = new Point(553, 378);
            txtDonGiaNhap.Margin = new Padding(2);
            txtDonGiaNhap.Name = "txtDonGiaNhap";
            txtDonGiaNhap.Size = new Size(148, 35);
            txtDonGiaNhap.TabIndex = 95;
            txtDonGiaNhap.TextChanged += txtDonGiaNhap_TextChanged;
            txtDonGiaNhap.KeyPress += txtDonGiaNhap_KeyPress;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(553, 116);
            label14.Margin = new Padding(2, 0, 2, 0);
            label14.Name = "label14";
            label14.Size = new Size(73, 20);
            label14.TabIndex = 94;
            label14.Text = "Phân khối";
            // 
            // txtPhanKhoi
            // 
            txtPhanKhoi.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPhanKhoi.Location = new Point(553, 138);
            txtPhanKhoi.Margin = new Padding(2);
            txtPhanKhoi.Name = "txtPhanKhoi";
            txtPhanKhoi.Size = new Size(148, 35);
            txtPhanKhoi.TabIndex = 93;
            txtPhanKhoi.KeyPress += txtPhanKhoi_KeyPress;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(553, 198);
            label13.Margin = new Padding(2, 0, 2, 0);
            label13.Name = "label13";
            label13.Size = new Size(109, 20);
            label13.TabIndex = 92;
            label13.Text = "Dung tích xăng";
            // 
            // txtDungTichXang
            // 
            txtDungTichXang.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDungTichXang.Location = new Point(553, 220);
            txtDungTichXang.Margin = new Padding(2);
            txtDungTichXang.Name = "txtDungTichXang";
            txtDungTichXang.Size = new Size(148, 35);
            txtDungTichXang.TabIndex = 91;
            txtDungTichXang.KeyPress += txtDungTichXang_KeyPress;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(553, 279);
            label12.Margin = new Padding(2, 0, 2, 0);
            label12.Name = "label12";
            label12.Size = new Size(99, 20);
            label12.TabIndex = 90;
            label12.Text = "Năm sản xuất";
            // 
            // txtNamSX
            // 
            txtNamSX.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNamSX.Location = new Point(553, 301);
            txtNamSX.Margin = new Padding(2);
            txtNamSX.MaxLength = 4;
            txtNamSX.Name = "txtNamSX";
            txtNamSX.Size = new Size(148, 35);
            txtNamSX.TabIndex = 89;
            txtNamSX.KeyPress += txtNamSX_KeyPress;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(276, 520);
            label11.Margin = new Padding(2, 0, 2, 0);
            label11.Name = "label11";
            label11.Size = new Size(127, 20);
            label11.TabIndex = 88;
            label11.Text = "Tên nước sản xuất";
            // 
            // txtTenNuocSX
            // 
            txtTenNuocSX.BackColor = SystemColors.Window;
            txtTenNuocSX.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenNuocSX.Location = new Point(276, 542);
            txtTenNuocSX.Margin = new Padding(2);
            txtTenNuocSX.Name = "txtTenNuocSX";
            txtTenNuocSX.ReadOnly = true;
            txtTenNuocSX.Size = new Size(210, 35);
            txtTenNuocSX.TabIndex = 87;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(277, 437);
            label10.Margin = new Padding(2, 0, 2, 0);
            label10.Name = "label10";
            label10.Size = new Size(77, 20);
            label10.TabIndex = 86;
            label10.Text = "Tên phanh";
            // 
            // txtTenPhanh
            // 
            txtTenPhanh.BackColor = SystemColors.Window;
            txtTenPhanh.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenPhanh.Location = new Point(276, 459);
            txtTenPhanh.Margin = new Padding(2);
            txtTenPhanh.Name = "txtTenPhanh";
            txtTenPhanh.ReadOnly = true;
            txtTenPhanh.Size = new Size(210, 35);
            txtTenPhanh.TabIndex = 85;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(277, 360);
            label9.Margin = new Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Size = new Size(65, 20);
            label9.TabIndex = 84;
            label9.Text = "Tên màu";
            // 
            // txtTenMau
            // 
            txtTenMau.BackColor = SystemColors.Window;
            txtTenMau.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenMau.Location = new Point(276, 382);
            txtTenMau.Margin = new Padding(2);
            txtTenMau.Name = "txtTenMau";
            txtTenMau.ReadOnly = true;
            txtTenMau.Size = new Size(210, 35);
            txtTenMau.TabIndex = 83;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(277, 279);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(61, 20);
            label8.TabIndex = 82;
            label8.Text = "Tên loại";
            // 
            // txtTenLoai
            // 
            txtTenLoai.BackColor = SystemColors.Window;
            txtTenLoai.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenLoai.Location = new Point(276, 301);
            txtTenLoai.Margin = new Padding(2);
            txtTenLoai.Name = "txtTenLoai";
            txtTenLoai.ReadOnly = true;
            txtTenLoai.Size = new Size(210, 35);
            txtTenLoai.TabIndex = 81;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(276, 116);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(69, 20);
            label7.TabIndex = 80;
            label7.Text = "Tên hàng";
            // 
            // txtTenHang
            // 
            txtTenHang.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenHang.Location = new Point(276, 138);
            txtTenHang.Margin = new Padding(2);
            txtTenHang.Name = "txtTenHang";
            txtTenHang.Size = new Size(210, 35);
            txtTenHang.TabIndex = 79;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(45, 520);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(125, 20);
            label6.TabIndex = 78;
            label6.Text = "Mã nước sản xuất";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(45, 437);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(75, 20);
            label5.TabIndex = 77;
            label5.Text = "Mã phanh";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(45, 360);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(63, 20);
            label4.TabIndex = 76;
            label4.Text = "Mã màu";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(45, 279);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(59, 20);
            label3.TabIndex = 75;
            label3.Text = "Mã loại";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(45, 116);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 74;
            label2.Text = "Mã hàng";
            // 
            // txtMaHang
            // 
            txtMaHang.Enabled = false;
            txtMaHang.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaHang.Location = new Point(45, 138);
            txtMaHang.Margin = new Padding(2);
            txtMaHang.Name = "txtMaHang";
            txtMaHang.Size = new Size(165, 35);
            txtMaHang.TabIndex = 73;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 0, 0);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1051, 87);
            panel1.TabIndex = 72;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 27.8571434F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(429, 15);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(180, 55);
            label1.TabIndex = 0;
            label1.Text = "Sửa xe";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(277, 198);
            label20.Margin = new Padding(2, 0, 2, 0);
            label20.Name = "label20";
            label20.Size = new Size(103, 20);
            label20.TabIndex = 113;
            label20.Text = "Hãng sản xuất";
            // 
            // txtHangSX
            // 
            txtHangSX.BackColor = SystemColors.Window;
            txtHangSX.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHangSX.Location = new Point(277, 220);
            txtHangSX.Margin = new Padding(2);
            txtHangSX.Name = "txtHangSX";
            txtHangSX.ReadOnly = true;
            txtHangSX.Size = new Size(210, 35);
            txtHangSX.TabIndex = 112;
            // 
            // cbMaHangSX
            // 
            cbMaHangSX.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMaHangSX.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbMaHangSX.FormattingEnabled = true;
            cbMaHangSX.Location = new Point(46, 220);
            cbMaHangSX.Margin = new Padding(2);
            cbMaHangSX.Name = "cbMaHangSX";
            cbMaHangSX.Size = new Size(165, 35);
            cbMaHangSX.TabIndex = 115;
            cbMaHangSX.SelectedIndexChanged += cbMaHangSX_SelectedIndexChanged;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(46, 198);
            label21.Margin = new Padding(2, 0, 2, 0);
            label21.Name = "label21";
            label21.Size = new Size(125, 20);
            label21.TabIndex = 114;
            label21.Text = "Mã hãng sản xuất";
            // 
            // cbMaNCC
            // 
            cbMaNCC.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMaNCC.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbMaNCC.FormattingEnabled = true;
            cbMaNCC.Location = new Point(46, 632);
            cbMaNCC.Margin = new Padding(2);
            cbMaNCC.Name = "cbMaNCC";
            cbMaNCC.Size = new Size(165, 35);
            cbMaNCC.TabIndex = 119;
            cbMaNCC.SelectedIndexChanged += cbMaNCC_SelectedIndexChanged;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(46, 610);
            label22.Margin = new Padding(2, 0, 2, 0);
            label22.Name = "label22";
            label22.Size = new Size(122, 20);
            label22.TabIndex = 118;
            label22.Text = "Mã nhà cung cấp";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(277, 610);
            label23.Margin = new Padding(2, 0, 2, 0);
            label23.Name = "label23";
            label23.Size = new Size(100, 20);
            label23.TabIndex = 117;
            label23.Text = "Nhà cung cấp";
            // 
            // txtNhaCungCap
            // 
            txtNhaCungCap.BackColor = SystemColors.Window;
            txtNhaCungCap.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNhaCungCap.Location = new Point(277, 632);
            txtNhaCungCap.Margin = new Padding(2);
            txtNhaCungCap.Name = "txtNhaCungCap";
            txtNhaCungCap.ReadOnly = true;
            txtNhaCungCap.Size = new Size(210, 35);
            txtNhaCungCap.TabIndex = 116;
            // 
            // frmHang_Sua
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1051, 723);
            Controls.Add(cbMaNCC);
            Controls.Add(label22);
            Controls.Add(label23);
            Controls.Add(txtNhaCungCap);
            Controls.Add(cbMaHangSX);
            Controls.Add(label21);
            Controls.Add(label20);
            Controls.Add(txtHangSX);
            Controls.Add(cbMaNuocSX);
            Controls.Add(cbMaPhanh);
            Controls.Add(cbMaMau);
            Controls.Add(cbMaLoai);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(btnOpen);
            Controls.Add(label19);
            Controls.Add(pictureBox1);
            Controls.Add(label18);
            Controls.Add(txtThoiGianBaoHanh);
            Controls.Add(label17);
            Controls.Add(txtSoLuong);
            Controls.Add(label16);
            Controls.Add(txtDonGiaBan);
            Controls.Add(label15);
            Controls.Add(txtDonGiaNhap);
            Controls.Add(label14);
            Controls.Add(txtPhanKhoi);
            Controls.Add(label13);
            Controls.Add(txtDungTichXang);
            Controls.Add(label12);
            Controls.Add(txtNamSX);
            Controls.Add(label11);
            Controls.Add(txtTenNuocSX);
            Controls.Add(label10);
            Controls.Add(txtTenPhanh);
            Controls.Add(label9);
            Controls.Add(txtTenMau);
            Controls.Add(label8);
            Controls.Add(txtTenLoai);
            Controls.Add(label7);
            Controls.Add(txtTenHang);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtMaHang);
            Controls.Add(panel1);
            Margin = new Padding(2);
            Name = "frmHang_Sua";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sửa hàng";
            Load += frmHang_Sua_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbMaNuocSX;
        private ComboBox cbMaPhanh;
        private ComboBox cbMaMau;
        private ComboBox cbMaLoai;
        private Button btnHuy;
        private Button btnLuu;
        private Button btnOpen;
        private Label label19;
        private PictureBox pictureBox1;
        private Label label18;
        private TextBox txtThoiGianBaoHanh;
        private Label label17;
        private TextBox txtSoLuong;
        private Label label16;
        private TextBox txtDonGiaBan;
        private Label label15;
        private TextBox txtDonGiaNhap;
        private Label label14;
        private TextBox txtPhanKhoi;
        private Label label13;
        private TextBox txtDungTichXang;
        private Label label12;
        private TextBox txtNamSX;
        private Label label11;
        private TextBox txtTenNuocSX;
        private Label label10;
        private TextBox txtTenPhanh;
        private Label label9;
        private TextBox txtTenMau;
        private Label label8;
        private TextBox txtTenLoai;
        private Label label7;
        private TextBox txtTenHang;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtMaHang;
        private Panel panel1;
        private Label label1;
        private Label label20;
        private TextBox txtHangSX;
        private ComboBox cbMaHangSX;
        private Label label21;
        private ComboBox cbMaNCC;
        private Label label22;
        private Label label23;
        private TextBox txtNhaCungCap;
    }
}