namespace Quan_ly_ban_xe_may_2025.Views
{
    partial class UsNhapHang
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UsNhapHang));
            groupBox1 = new GroupBox();
            txtTimkiem = new TextBox();
            cbTimkiem = new ComboBox();
            dgvDMHang = new DataGridView();
            btnSuaSoLuong = new Button();
            btnXoaSP = new Button();
            btnTang = new Button();
            btnGiam = new Button();
            txtSoLuong = new TextBox();
            btnThemSP = new Button();
            label4 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            dgvDMChon = new DataGridView();
            MaHang = new DataGridViewTextBoxColumn();
            TenHang = new DataGridViewTextBoxColumn();
            TheLoai = new DataGridViewTextBoxColumn();
            PhanKhoi = new DataGridViewTextBoxColumn();
            MauSac = new DataGridViewTextBoxColumn();
            SL = new DataGridViewTextBoxColumn();
            DonGiaNhap = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            txtMaNV = new TextBox();
            cbNV = new ComboBox();
            label3 = new Label();
            txtMaHDN = new TextBox();
            label1 = new Label();
            txtMaNCC = new TextBox();
            cbNCC = new ComboBox();
            label6 = new Label();
            txtTongTien = new TextBox();
            label5 = new Label();
            btnThanhToan = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDMHang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDMChon).BeginInit();
            SuspendLayout();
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
            groupBox1.TabIndex = 16;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tìm kiếm";
            // 
            // txtTimkiem
            // 
            txtTimkiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTimkiem.BackColor = SystemColors.Info;
            txtTimkiem.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTimkiem.Location = new Point(227, 31);
            txtTimkiem.Margin = new Padding(2);
            txtTimkiem.Name = "txtTimkiem";
            txtTimkiem.Size = new Size(351, 35);
            txtTimkiem.TabIndex = 1;
            // 
            // cbTimkiem
            // 
            cbTimkiem.BackColor = SystemColors.Info;
            cbTimkiem.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTimkiem.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbTimkiem.FormattingEnabled = true;
            cbTimkiem.Items.AddRange(new object[] { "Tất cả", "Mã NCC", "Tên NCC", "Địa chỉ", "Điện thoại" });
            cbTimkiem.Location = new Point(25, 30);
            cbTimkiem.Margin = new Padding(2);
            cbTimkiem.Name = "cbTimkiem";
            cbTimkiem.Size = new Size(198, 35);
            cbTimkiem.TabIndex = 0;
            // 
            // dgvDMHang
            // 
            dgvDMHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDMHang.BackgroundColor = SystemColors.ButtonHighlight;
            dgvDMHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvDMHang.DefaultCellStyle = dataGridViewCellStyle3;
            dgvDMHang.Location = new Point(17, 106);
            dgvDMHang.Margin = new Padding(2);
            dgvDMHang.Name = "dgvDMHang";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvDMHang.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvDMHang.RowHeadersWidth = 72;
            dgvDMHang.Size = new Size(602, 594);
            dgvDMHang.TabIndex = 24;
            dgvDMHang.CellClick += dgvDMHang_CellClick;
            // 
            // btnSuaSoLuong
            // 
            btnSuaSoLuong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSuaSoLuong.BackColor = Color.Yellow;
            btnSuaSoLuong.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuaSoLuong.ForeColor = Color.Black;
            btnSuaSoLuong.Location = new Point(780, 704);
            btnSuaSoLuong.Margin = new Padding(2);
            btnSuaSoLuong.Name = "btnSuaSoLuong";
            btnSuaSoLuong.Size = new Size(133, 41);
            btnSuaSoLuong.TabIndex = 29;
            btnSuaSoLuong.Text = "Sửa số lượng";
            btnSuaSoLuong.UseVisualStyleBackColor = false;
            btnSuaSoLuong.Click += btnSuaSoLuong_Click;
            // 
            // btnXoaSP
            // 
            btnXoaSP.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnXoaSP.BackColor = Color.Red;
            btnXoaSP.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoaSP.ForeColor = Color.Black;
            btnXoaSP.Location = new Point(952, 704);
            btnXoaSP.Margin = new Padding(2);
            btnXoaSP.Name = "btnXoaSP";
            btnXoaSP.Size = new Size(143, 41);
            btnXoaSP.TabIndex = 30;
            btnXoaSP.Text = "Xóa sản phẩm";
            btnXoaSP.UseVisualStyleBackColor = false;
            btnXoaSP.Click += btnXoaSP_Click;
            // 
            // btnTang
            // 
            btnTang.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnTang.Image = (Image)resources.GetObject("btnTang.Image");
            btnTang.Location = new Point(211, 713);
            btnTang.Name = "btnTang";
            btnTang.Size = new Size(25, 25);
            btnTang.TabIndex = 58;
            btnTang.UseVisualStyleBackColor = true;
            btnTang.Click += btnTang_Click;
            // 
            // btnGiam
            // 
            btnGiam.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnGiam.Image = (Image)resources.GetObject("btnGiam.Image");
            btnGiam.Location = new Point(119, 713);
            btnGiam.Name = "btnGiam";
            btnGiam.Size = new Size(25, 25);
            btnGiam.TabIndex = 57;
            btnGiam.UseVisualStyleBackColor = true;
            btnGiam.Click += btnGiam_Click;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtSoLuong.Font = new Font("Segoe UI", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSoLuong.ForeColor = Color.Brown;
            txtSoLuong.Location = new Point(149, 704);
            txtSoLuong.Margin = new Padding(2);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(57, 39);
            txtSoLuong.TabIndex = 56;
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
            btnThemSP.TabIndex = 55;
            btnThemSP.Text = "Thêm sản phẩm";
            btnThemSP.UseVisualStyleBackColor = false;
            btnThemSP.Click += btnThemSP_Click;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(18, 711);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(96, 25);
            label4.TabIndex = 54;
            label4.Text = "Số lượng: ";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(785, 19);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 65;
            label2.Text = "Ảnh xe";
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox1.BackColor = Color.White;
            pictureBox1.Location = new Point(843, 19);
            pictureBox1.Margin = new Padding(2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(274, 198);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 64;
            pictureBox1.TabStop = false;
            // 
            // dgvDMChon
            // 
            dgvDMChon.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            dgvDMChon.BackgroundColor = SystemColors.ButtonHighlight;
            dgvDMChon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDMChon.Columns.AddRange(new DataGridViewColumn[] { MaHang, TenHang, TheLoai, PhanKhoi, MauSac, SL, DonGiaNhap, ThanhTien });
            dgvDMChon.Location = new Point(669, 428);
            dgvDMChon.Margin = new Padding(2);
            dgvDMChon.Name = "dgvDMChon";
            dgvDMChon.RowHeadersWidth = 72;
            dgvDMChon.Size = new Size(548, 272);
            dgvDMChon.TabIndex = 63;
            dgvDMChon.CellClick += dgvDMChon_CellClick;
            // 
            // MaHang
            // 
            MaHang.HeaderText = "Mã Hàng";
            MaHang.MinimumWidth = 6;
            MaHang.Name = "MaHang";
            MaHang.Width = 125;
            // 
            // TenHang
            // 
            TenHang.HeaderText = "Tên hàng";
            TenHang.MinimumWidth = 6;
            TenHang.Name = "TenHang";
            TenHang.Width = 125;
            // 
            // TheLoai
            // 
            TheLoai.HeaderText = "Thể loại";
            TheLoai.MinimumWidth = 6;
            TheLoai.Name = "TheLoai";
            TheLoai.Width = 125;
            // 
            // PhanKhoi
            // 
            PhanKhoi.HeaderText = "Phân khối";
            PhanKhoi.MinimumWidth = 6;
            PhanKhoi.Name = "PhanKhoi";
            PhanKhoi.Width = 125;
            // 
            // MauSac
            // 
            MauSac.HeaderText = "Màu sắc";
            MauSac.MinimumWidth = 6;
            MauSac.Name = "MauSac";
            MauSac.Width = 125;
            // 
            // SL
            // 
            SL.HeaderText = "Số lượng";
            SL.MinimumWidth = 6;
            SL.Name = "SL";
            SL.Width = 125;
            // 
            // DonGiaNhap
            // 
            DonGiaNhap.HeaderText = "Đơn giá nhập";
            DonGiaNhap.MinimumWidth = 6;
            DonGiaNhap.Name = "DonGiaNhap";
            DonGiaNhap.Width = 125;
            // 
            // ThanhTien
            // 
            ThanhTien.HeaderText = "Thành tiền";
            ThanhTien.MinimumWidth = 6;
            ThanhTien.Name = "ThanhTien";
            ThanhTien.Width = 125;
            // 
            // txtMaNV
            // 
            txtMaNV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtMaNV.Enabled = false;
            txtMaNV.Location = new Point(843, 303);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.ReadOnly = true;
            txtMaNV.Size = new Size(252, 27);
            txtMaNV.TabIndex = 72;
            // 
            // cbNV
            // 
            cbNV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cbNV.DropDownStyle = ComboBoxStyle.DropDownList;
            cbNV.DropDownWidth = 360;
            cbNV.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbNV.FormattingEnabled = true;
            cbNV.Location = new Point(843, 263);
            cbNV.Margin = new Padding(2);
            cbNV.Name = "cbNV";
            cbNV.Size = new Size(359, 35);
            cbNV.TabIndex = 69;
            cbNV.SelectedIndexChanged += cbNV_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(669, 264);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(100, 28);
            label3.TabIndex = 68;
            label3.Text = "Nhân viên";
            // 
            // txtMaHDN
            // 
            txtMaHDN.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtMaHDN.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaHDN.Location = new Point(843, 221);
            txtMaHDN.Margin = new Padding(2);
            txtMaHDN.Name = "txtMaHDN";
            txtMaHDN.ReadOnly = true;
            txtMaHDN.Size = new Size(359, 35);
            txtMaHDN.TabIndex = 67;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(669, 222);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(163, 28);
            label1.TabIndex = 66;
            label1.Text = "Mã đơn đặt hàng";
            // 
            // txtMaNCC
            // 
            txtMaNCC.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtMaNCC.Enabled = false;
            txtMaNCC.Location = new Point(843, 384);
            txtMaNCC.Name = "txtMaNCC";
            txtMaNCC.ReadOnly = true;
            txtMaNCC.Size = new Size(252, 27);
            txtMaNCC.TabIndex = 75;
            // 
            // cbNCC
            // 
            cbNCC.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cbNCC.DropDownStyle = ComboBoxStyle.DropDownList;
            cbNCC.DropDownWidth = 360;
            cbNCC.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbNCC.FormattingEnabled = true;
            cbNCC.Location = new Point(843, 344);
            cbNCC.Margin = new Padding(2);
            cbNCC.Name = "cbNCC";
            cbNCC.Size = new Size(359, 35);
            cbNCC.TabIndex = 74;
            cbNCC.SelectedIndexChanged += cbNCC_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(669, 345);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(132, 28);
            label6.TabIndex = 73;
            label6.Text = "Nhà cung cấp";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtTongTien
            // 
            txtTongTien.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            txtTongTien.Font = new Font("Segoe UI", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTongTien.ForeColor = Color.FromArgb(192, 0, 0);
            txtTongTien.Location = new Point(851, 756);
            txtTongTien.Margin = new Padding(2);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.ReadOnly = true;
            txtTongTien.Size = new Size(234, 39);
            txtTongTien.TabIndex = 78;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(750, 762);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(114, 28);
            label5.TabIndex = 77;
            label5.Text = "Tổng tiền: ";
            // 
            // btnThanhToan
            // 
            btnThanhToan.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnThanhToan.BackColor = Color.FromArgb(0, 192, 0);
            btnThanhToan.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThanhToan.ForeColor = Color.Black;
            btnThanhToan.Location = new Point(1089, 754);
            btnThanhToan.Margin = new Padding(2);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(128, 41);
            btnThanhToan.TabIndex = 76;
            btnThanhToan.Text = "Thanh toán";
            btnThanhToan.UseVisualStyleBackColor = false;
            btnThanhToan.Click += btnThanhToan_Click;
            // 
            // UsNhapHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtTongTien);
            Controls.Add(label5);
            Controls.Add(btnThanhToan);
            Controls.Add(txtMaNCC);
            Controls.Add(cbNCC);
            Controls.Add(label6);
            Controls.Add(txtMaNV);
            Controls.Add(cbNV);
            Controls.Add(label3);
            Controls.Add(txtMaHDN);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(dgvDMChon);
            Controls.Add(btnTang);
            Controls.Add(btnGiam);
            Controls.Add(txtSoLuong);
            Controls.Add(btnThemSP);
            Controls.Add(label4);
            Controls.Add(btnXoaSP);
            Controls.Add(btnSuaSoLuong);
            Controls.Add(dgvDMHang);
            Controls.Add(groupBox1);
            Margin = new Padding(2);
            Name = "UsNhapHang";
            Size = new Size(1251, 811);
            Load += UsNhapHang_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDMHang).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDMChon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtTimkiem;
        private ComboBox cbTimkiem;
        private DataGridView dgvDMHang;
        private Button btnSuaSoLuong;
        private Button btnXoaSP;
        private Button btnTang;
        private Button btnGiam;
        private TextBox txtSoLuong;
        private Button btnThemSP;
        private Label label4;
        private Label label2;
        private PictureBox pictureBox1;
        private DataGridView dgvDMChon;
        private TextBox txtMaNV;
        private ComboBox cbNV;
        private Label label3;
        private TextBox txtMaHDN;
        private Label label1;
        private TextBox txtMaNCC;
        private ComboBox cbNCC;
        private Label label6;
        private TextBox txtTongTien;
        private Label label5;
        private Button btnThanhToan;
        private DataGridViewTextBoxColumn MaHang;
        private DataGridViewTextBoxColumn TenHang;
        private DataGridViewTextBoxColumn TheLoai;
        private DataGridViewTextBoxColumn PhanKhoi;
        private DataGridViewTextBoxColumn MauSac;
        private DataGridViewTextBoxColumn SL;
        private DataGridViewTextBoxColumn DonGiaNhap;
        private DataGridViewTextBoxColumn ThanhTien;
    }
}
