namespace Quan_ly_ban_xe_may_2025.Views
{
    partial class UsBanHang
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UsBanHang));
            btnXoaSP = new Button();
            btnSuaSoLuong = new Button();
            dgvDMChon = new DataGridView();
            MaHang = new DataGridViewTextBoxColumn();
            TenHang = new DataGridViewTextBoxColumn();
            TenLoai = new DataGridViewTextBoxColumn();
            PhanKhoi = new DataGridViewTextBoxColumn();
            TenMau = new DataGridViewTextBoxColumn();
            SL = new DataGridViewTextBoxColumn();
            DonGiaBan = new DataGridViewTextBoxColumn();
            GiamGia = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            dgvDMHang = new DataGridView();
            cbNV = new ComboBox();
            label3 = new Label();
            txtMaHDB = new TextBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            txtTimkiem = new TextBox();
            cbTimkiem = new ComboBox();
            txtTongTien = new TextBox();
            label5 = new Label();
            btnThanhToan = new Button();
            txtSoLuong = new TextBox();
            btnThemSP = new Button();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            cbKhach = new ComboBox();
            label6 = new Label();
            btnGiam = new Button();
            btnTang = new Button();
            txtMaNV = new TextBox();
            txtMaKhach = new TextBox();
            label7 = new Label();
            txtGiamGia = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvDMChon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDMHang).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnXoaSP
            // 
            btnXoaSP.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnXoaSP.BackColor = Color.Red;
            btnXoaSP.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoaSP.ForeColor = Color.Black;
            btnXoaSP.Location = new Point(973, 708);
            btnXoaSP.Margin = new Padding(2);
            btnXoaSP.Name = "btnXoaSP";
            btnXoaSP.Size = new Size(143, 41);
            btnXoaSP.TabIndex = 41;
            btnXoaSP.Text = "Xóa sản phẩm";
            btnXoaSP.UseVisualStyleBackColor = false;
            btnXoaSP.Click += btnXoaSP_Click;
            // 
            // btnSuaSoLuong
            // 
            btnSuaSoLuong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSuaSoLuong.BackColor = Color.Yellow;
            btnSuaSoLuong.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuaSoLuong.ForeColor = Color.Black;
            btnSuaSoLuong.Location = new Point(793, 708);
            btnSuaSoLuong.Margin = new Padding(2);
            btnSuaSoLuong.Name = "btnSuaSoLuong";
            btnSuaSoLuong.Size = new Size(133, 41);
            btnSuaSoLuong.TabIndex = 40;
            btnSuaSoLuong.Text = "Sửa số lượng";
            btnSuaSoLuong.UseVisualStyleBackColor = false;
            btnSuaSoLuong.Click += btnSuaSoLuong_Click;
            // 
            // dgvDMChon
            // 
            dgvDMChon.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            dgvDMChon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvDMChon.BackgroundColor = SystemColors.ButtonHighlight;
            dgvDMChon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDMChon.Columns.AddRange(new DataGridViewColumn[] { MaHang, TenHang, TenLoai, PhanKhoi, TenMau, SL, DonGiaBan, GiamGia, ThanhTien });
            dgvDMChon.Location = new Point(669, 428);
            dgvDMChon.Margin = new Padding(2);
            dgvDMChon.Name = "dgvDMChon";
            dgvDMChon.RowHeadersWidth = 72;
            dgvDMChon.Size = new Size(548, 271);
            dgvDMChon.TabIndex = 39;
            dgvDMChon.CellClick += dgvDMChon_CellClick;
            // 
            // MaHang
            // 
            MaHang.HeaderText = "Mã Hàng";
            MaHang.MinimumWidth = 6;
            MaHang.Name = "MaHang";
            MaHang.Width = 99;
            // 
            // TenHang
            // 
            TenHang.HeaderText = "Tên Hàng";
            TenHang.MinimumWidth = 6;
            TenHang.Name = "TenHang";
            TenHang.Width = 101;
            // 
            // TenLoai
            // 
            TenLoai.HeaderText = "Thể loại";
            TenLoai.MinimumWidth = 6;
            TenLoai.Name = "TenLoai";
            TenLoai.Width = 91;
            // 
            // PhanKhoi
            // 
            PhanKhoi.HeaderText = "Phân khối";
            PhanKhoi.MinimumWidth = 6;
            PhanKhoi.Name = "PhanKhoi";
            PhanKhoi.Width = 102;
            // 
            // TenMau
            // 
            TenMau.HeaderText = "Màu sắc";
            TenMau.MinimumWidth = 6;
            TenMau.Name = "TenMau";
            TenMau.Width = 92;
            // 
            // SL
            // 
            SL.HeaderText = "Số lượng";
            SL.MinimumWidth = 6;
            SL.Name = "SL";
            SL.Width = 98;
            // 
            // DonGiaBan
            // 
            DonGiaBan.HeaderText = "Đơn giá bán";
            DonGiaBan.MinimumWidth = 6;
            DonGiaBan.Name = "DonGiaBan";
            DonGiaBan.Width = 120;
            // 
            // GiamGia
            // 
            GiamGia.HeaderText = "Giảm giá";
            GiamGia.MinimumWidth = 6;
            GiamGia.Name = "GiamGia";
            GiamGia.ReadOnly = true;
            GiamGia.Width = 98;
            // 
            // ThanhTien
            // 
            ThanhTien.HeaderText = "Thành tiền";
            ThanhTien.MinimumWidth = 6;
            ThanhTien.Name = "ThanhTien";
            ThanhTien.Width = 107;
            // 
            // dgvDMHang
            // 
            dgvDMHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDMHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDMHang.BackgroundColor = SystemColors.ButtonHighlight;
            dgvDMHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDMHang.Location = new Point(17, 106);
            dgvDMHang.Margin = new Padding(2);
            dgvDMHang.Name = "dgvDMHang";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvDMHang.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDMHang.RowHeadersWidth = 72;
            dgvDMHang.Size = new Size(602, 593);
            dgvDMHang.TabIndex = 38;
            dgvDMHang.CellClick += dgvDMHang_CellClick;
            // 
            // cbNV
            // 
            cbNV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cbNV.DropDownHeight = 200;
            cbNV.DropDownStyle = ComboBoxStyle.DropDownList;
            cbNV.DropDownWidth = 360;
            cbNV.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbNV.FormattingEnabled = true;
            cbNV.IntegralHeight = false;
            cbNV.Location = new Point(843, 275);
            cbNV.Margin = new Padding(2);
            cbNV.Name = "cbNV";
            cbNV.Size = new Size(359, 35);
            cbNV.TabIndex = 37;
            cbNV.SelectedIndexChanged += cbMaNV_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(669, 276);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(100, 28);
            label3.TabIndex = 36;
            label3.Text = "Nhân viên";
            // 
            // txtMaHDB
            // 
            txtMaHDB.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtMaHDB.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaHDB.Location = new Point(843, 233);
            txtMaHDB.Margin = new Padding(2);
            txtMaHDB.Name = "txtMaHDB";
            txtMaHDB.ReadOnly = true;
            txtMaHDB.Size = new Size(359, 35);
            txtMaHDB.TabIndex = 33;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(669, 234);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(156, 28);
            label1.TabIndex = 32;
            label1.Text = "Mã hóa đơn bán";
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.BackColor = SystemColors.ControlLightLight;
            groupBox1.Controls.Add(txtTimkiem);
            groupBox1.Controls.Add(cbTimkiem);
            groupBox1.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(17, 17);
            groupBox1.Margin = new Padding(2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2);
            groupBox1.Size = new Size(602, 85);
            groupBox1.TabIndex = 31;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tìm kiếm";
            // 
            // txtTimkiem
            // 
            txtTimkiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTimkiem.BackColor = SystemColors.Info;
            txtTimkiem.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTimkiem.Location = new Point(227, 30);
            txtTimkiem.Margin = new Padding(2);
            txtTimkiem.Name = "txtTimkiem";
            txtTimkiem.Size = new Size(349, 35);
            txtTimkiem.TabIndex = 1;
            txtTimkiem.TextChanged += txtTimkiem_TextChanged;
            // 
            // cbTimkiem
            // 
            cbTimkiem.BackColor = SystemColors.Info;
            cbTimkiem.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTimkiem.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbTimkiem.FormattingEnabled = true;
            cbTimkiem.Location = new Point(25, 30);
            cbTimkiem.Margin = new Padding(2);
            cbTimkiem.Name = "cbTimkiem";
            cbTimkiem.Size = new Size(198, 35);
            cbTimkiem.TabIndex = 0;
            // 
            // txtTongTien
            // 
            txtTongTien.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            txtTongTien.Font = new Font("Segoe UI", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTongTien.ForeColor = Color.FromArgb(192, 0, 0);
            txtTongTien.Location = new Point(851, 754);
            txtTongTien.Margin = new Padding(2);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.ReadOnly = true;
            txtTongTien.Size = new Size(234, 39);
            txtTongTien.TabIndex = 47;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(750, 760);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(114, 28);
            label5.TabIndex = 46;
            label5.Text = "Tổng tiền: ";
            // 
            // btnThanhToan
            // 
            btnThanhToan.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnThanhToan.BackColor = Color.FromArgb(0, 192, 0);
            btnThanhToan.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThanhToan.ForeColor = Color.Black;
            btnThanhToan.Location = new Point(1089, 752);
            btnThanhToan.Margin = new Padding(2);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(128, 41);
            btnThanhToan.TabIndex = 45;
            btnThanhToan.Text = "Thanh toán";
            btnThanhToan.UseVisualStyleBackColor = false;
            btnThanhToan.Click += btnThanhToan_Click;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtSoLuong.Font = new Font("Segoe UI", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSoLuong.ForeColor = Color.Brown;
            txtSoLuong.Location = new Point(151, 705);
            txtSoLuong.Margin = new Padding(2);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(57, 39);
            txtSoLuong.TabIndex = 44;
            txtSoLuong.TextAlign = HorizontalAlignment.Center;
            // 
            // btnThemSP
            // 
            btnThemSP.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnThemSP.BackColor = Color.FromArgb(0, 192, 0);
            btnThemSP.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThemSP.ForeColor = SystemColors.ActiveCaptionText;
            btnThemSP.Location = new Point(164, 752);
            btnThemSP.Margin = new Padding(2);
            btnThemSP.Name = "btnThemSP";
            btnThemSP.Size = new Size(257, 41);
            btnThemSP.TabIndex = 43;
            btnThemSP.Text = "Thêm sản phẩm";
            btnThemSP.UseVisualStyleBackColor = false;
            btnThemSP.Click += btnThemSP_Click;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(20, 714);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(96, 25);
            label4.TabIndex = 42;
            label4.Text = "Số lượng: ";
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox1.BackColor = Color.White;
            pictureBox1.Location = new Point(843, 17);
            pictureBox1.Margin = new Padding(2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(274, 212);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 48;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(785, 17);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 49;
            label2.Text = "Ảnh xe";
            // 
            // cbKhach
            // 
            cbKhach.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cbKhach.DropDownHeight = 200;
            cbKhach.DropDownStyle = ComboBoxStyle.DropDownList;
            cbKhach.DropDownWidth = 360;
            cbKhach.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbKhach.FormattingEnabled = true;
            cbKhach.IntegralHeight = false;
            cbKhach.Location = new Point(843, 347);
            cbKhach.Margin = new Padding(2);
            cbKhach.Name = "cbKhach";
            cbKhach.Size = new Size(359, 35);
            cbKhach.TabIndex = 51;
            cbKhach.SelectedIndexChanged += cbMaKhach_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(669, 348);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(114, 28);
            label6.TabIndex = 50;
            label6.Text = "Khách hàng";
            // 
            // btnGiam
            // 
            btnGiam.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnGiam.Image = (Image)resources.GetObject("btnGiam.Image");
            btnGiam.Location = new Point(121, 714);
            btnGiam.Name = "btnGiam";
            btnGiam.Size = new Size(25, 25);
            btnGiam.TabIndex = 52;
            btnGiam.UseVisualStyleBackColor = true;
            btnGiam.Click += btnGiam_Click;
            // 
            // btnTang
            // 
            btnTang.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnTang.Image = (Image)resources.GetObject("btnTang.Image");
            btnTang.Location = new Point(213, 714);
            btnTang.Name = "btnTang";
            btnTang.Size = new Size(25, 25);
            btnTang.TabIndex = 53;
            btnTang.UseVisualStyleBackColor = true;
            btnTang.Click += btnTang_Click;
            // 
            // txtMaNV
            // 
            txtMaNV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtMaNV.Enabled = false;
            txtMaNV.Location = new Point(843, 315);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.ReadOnly = true;
            txtMaNV.Size = new Size(252, 27);
            txtMaNV.TabIndex = 54;
            // 
            // txtMaKhach
            // 
            txtMaKhach.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtMaKhach.Enabled = false;
            txtMaKhach.Location = new Point(843, 387);
            txtMaKhach.Name = "txtMaKhach";
            txtMaKhach.ReadOnly = true;
            txtMaKhach.Size = new Size(252, 27);
            txtMaKhach.TabIndex = 55;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11.1428576F);
            label7.Location = new Point(334, 714);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(91, 25);
            label7.TabIndex = 56;
            label7.Text = "Giảm giá:";
            // 
            // txtGiamGia
            // 
            txtGiamGia.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            txtGiamGia.Font = new Font("Segoe UI", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtGiamGia.ForeColor = Color.Brown;
            txtGiamGia.Location = new Point(420, 705);
            txtGiamGia.Margin = new Padding(2);
            txtGiamGia.Name = "txtGiamGia";
            txtGiamGia.Size = new Size(199, 39);
            txtGiamGia.TabIndex = 58;
            txtGiamGia.TextAlign = HorizontalAlignment.Center;
            txtGiamGia.TextChanged += txtGiamGia_TextChanged;
            txtGiamGia.KeyPress += txtGiamGia_KeyPress;
            // 
            // UsBanHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtGiamGia);
            Controls.Add(label7);
            Controls.Add(txtMaKhach);
            Controls.Add(txtMaNV);
            Controls.Add(btnTang);
            Controls.Add(btnGiam);
            Controls.Add(cbKhach);
            Controls.Add(label6);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(txtTongTien);
            Controls.Add(label5);
            Controls.Add(btnThanhToan);
            Controls.Add(txtSoLuong);
            Controls.Add(btnThemSP);
            Controls.Add(label4);
            Controls.Add(btnXoaSP);
            Controls.Add(btnSuaSoLuong);
            Controls.Add(dgvDMChon);
            Controls.Add(dgvDMHang);
            Controls.Add(cbNV);
            Controls.Add(label3);
            Controls.Add(txtMaHDB);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Margin = new Padding(2);
            Name = "UsBanHang";
            Size = new Size(1251, 811);
            Load += UsBanHang_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDMChon).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDMHang).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnXoaSP;
        private Button btnSuaSoLuong;
        private DataGridView dgvDMChon;
        private DataGridView dgvDMHang;
        private ComboBox cbNV;
        private Label label3;
        private TextBox txtMaHDB;
        private Label label1;
        private GroupBox groupBox1;
        private TextBox txtTimkiem;
        private ComboBox cbTimkiem;
        private TextBox txtTongTien;
        private Label label5;
        private Button btnThanhToan;
        private TextBox txtSoLuong;
        private Button btnThemSP;
        private Label label4;
        private PictureBox pictureBox1;
        private Label label2;
        private ComboBox cbKhach;
        private Label label6;
        private Button btnGiam;
        private Button btnTang;
        private TextBox txtMaNV;
        private TextBox txtMaKhach;
        private Label label7;
        private TextBox txtGiamGia;
        private DataGridViewTextBoxColumn MaHang;
        private DataGridViewTextBoxColumn TenHang;
        private DataGridViewTextBoxColumn TenLoai;
        private DataGridViewTextBoxColumn PhanKhoi;
        private DataGridViewTextBoxColumn TenMau;
        private DataGridViewTextBoxColumn SL;
        private DataGridViewTextBoxColumn DonGiaBan;
        private DataGridViewTextBoxColumn GiamGia;
        private DataGridViewTextBoxColumn ThanhTien;
    }
}
