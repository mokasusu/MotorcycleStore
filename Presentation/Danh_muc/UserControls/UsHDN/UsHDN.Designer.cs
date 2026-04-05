namespace Quan_ly_ban_xe_may_2025.Views
{
    partial class UsHDN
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UsHDN));
            dgvHDN = new DataGridView();
            groupBox1 = new GroupBox();
            txtTimkiem = new TextBox();
            cbTimkiem = new ComboBox();
            panel1 = new Panel();
            panelThongTin = new Panel();
            pictureBox2 = new PictureBox();
            groupBox3 = new GroupBox();
            lbMaHang = new Label();
            label11 = new Label();
            label9 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtThanhTien = new TextBox();
            txtSoLuong = new TextBox();
            txtDonGiaNhap = new TextBox();
            cbMaHang = new ComboBox();
            groupBox2 = new GroupBox();
            mskNgayNhap = new MaskedTextBox();
            label1 = new Label();
            lbMaNCC = new Label();
            lbMaNV = new Label();
            label8 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            txtTongTien = new TextBox();
            txtMaHDN = new TextBox();
            cbNCC = new ComboBox();
            cbNV = new ComboBox();
            lbTitle = new Label();
            panelChucNang = new Panel();
            btnPDF = new Button();
            btnExcel = new Button();
            btnHuy = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            panel3 = new Panel();
            dgvChiTietHDN = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvHDN).BeginInit();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            panelThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            panelChucNang.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHDN).BeginInit();
            SuspendLayout();
            // 
            // dgvHDN
            // 
            dgvHDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHDN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHDN.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvHDN.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvHDN.ColumnHeadersHeight = 70;
            dgvHDN.Location = new Point(17, 94);
            dgvHDN.Name = "dgvHDN";
            dgvHDN.RowHeadersWidth = 51;
            dataGridViewCellStyle2.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvHDN.RowsDefaultCellStyle = dataGridViewCellStyle2;
            dgvHDN.Size = new Size(775, 826);
            dgvHDN.TabIndex = 19;
            dgvHDN.CellClick += dgvHDN_CellClick;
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
            groupBox1.Size = new Size(776, 72);
            groupBox1.TabIndex = 18;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tìm kiếm";
            // 
            // txtTimkiem
            // 
            txtTimkiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTimkiem.BackColor = SystemColors.Info;
            txtTimkiem.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTimkiem.Location = new Point(228, 23);
            txtTimkiem.Margin = new Padding(2);
            txtTimkiem.Name = "txtTimkiem";
            txtTimkiem.Size = new Size(533, 35);
            txtTimkiem.TabIndex = 1;
            txtTimkiem.TextChanged += txtTimkiem_TextChanged;
            // 
            // cbTimkiem
            // 
            cbTimkiem.BackColor = SystemColors.Info;
            cbTimkiem.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTimkiem.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbTimkiem.FormattingEnabled = true;
            cbTimkiem.Items.AddRange(new object[] { "Tất cả", "Mã NCC", "Tên NCC", "Địa chỉ", "Điện thoại" });
            cbTimkiem.Location = new Point(19, 23);
            cbTimkiem.Margin = new Padding(2);
            cbTimkiem.Name = "cbTimkiem";
            cbTimkiem.Size = new Size(205, 35);
            cbTimkiem.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvHDN);
            panel1.Controls.Add(groupBox1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(798, 935);
            panel1.TabIndex = 20;
            // 
            // panelThongTin
            // 
            panelThongTin.Controls.Add(pictureBox2);
            panelThongTin.Controls.Add(groupBox3);
            panelThongTin.Controls.Add(groupBox2);
            panelThongTin.Controls.Add(lbTitle);
            panelThongTin.Dock = DockStyle.Top;
            panelThongTin.Location = new Point(798, 0);
            panelThongTin.Name = "panelThongTin";
            panelThongTin.Size = new Size(826, 502);
            panelThongTin.TabIndex = 25;
            // 
            // pictureBox2
            // 
            pictureBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox2.BackColor = SystemColors.ButtonHighlight;
            pictureBox2.Location = new Point(460, 17);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(350, 350);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lbMaHang);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(label3);
            groupBox3.Controls.Add(label2);
            groupBox3.Controls.Add(txtThanhTien);
            groupBox3.Controls.Add(txtSoLuong);
            groupBox3.Controls.Add(txtDonGiaNhap);
            groupBox3.Controls.Add(cbMaHang);
            groupBox3.Location = new Point(6, 373);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(804, 125);
            groupBox3.TabIndex = 7;
            groupBox3.TabStop = false;
            groupBox3.Text = "CHI TIẾT";
            // 
            // lbMaHang
            // 
            lbMaHang.AutoSize = true;
            lbMaHang.Font = new Font("Segoe UI", 8F);
            lbMaHang.ForeColor = SystemColors.Highlight;
            lbMaHang.Location = new Point(143, 59);
            lbMaHang.Name = "lbMaHang";
            lbMaHang.Size = new Size(0, 19);
            lbMaHang.TabIndex = 17;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(444, 81);
            label11.Name = "label11";
            label11.Size = new Size(78, 20);
            label11.TabIndex = 16;
            label11.Text = "Thành tiền";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(55, 80);
            label9.Name = "label9";
            label9.Size = new Size(67, 20);
            label9.TabIndex = 14;
            label9.Text = "số lượng";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(442, 31);
            label3.Name = "label3";
            label3.Size = new Size(99, 20);
            label3.TabIndex = 13;
            label3.Text = "Đơn giá nhập";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(55, 31);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 12;
            label2.Text = "Mã Hàng";
            // 
            // txtThanhTien
            // 
            txtThanhTien.Location = new Point(543, 77);
            txtThanhTien.Name = "txtThanhTien";
            txtThanhTien.Size = new Size(216, 27);
            txtThanhTien.TabIndex = 11;
            txtThanhTien.TextChanged += txtThanhTien_TextChanged;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(143, 78);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(204, 27);
            txtSoLuong.TabIndex = 9;
            txtSoLuong.TextChanged += txtSoLuong_TextChanged;
            txtSoLuong.KeyPress += txtSoLuong_KeyPress;
            // 
            // txtDonGiaNhap
            // 
            txtDonGiaNhap.Location = new Point(543, 28);
            txtDonGiaNhap.Name = "txtDonGiaNhap";
            txtDonGiaNhap.Size = new Size(216, 27);
            txtDonGiaNhap.TabIndex = 8;
            txtDonGiaNhap.TextChanged += txtDonGiaNhap_TextChanged;
            txtDonGiaNhap.KeyPress += txtDonGiaNhap_KeyPress;
            // 
            // cbMaHang
            // 
            cbMaHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMaHang.FormattingEnabled = true;
            cbMaHang.Location = new Point(143, 28);
            cbMaHang.Name = "cbMaHang";
            cbMaHang.Size = new Size(204, 28);
            cbMaHang.TabIndex = 8;
            cbMaHang.TextChanged += cbMaHang_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(mskNgayNhap);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(lbMaNCC);
            groupBox2.Controls.Add(lbMaNV);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(txtTongTien);
            groupBox2.Controls.Add(txtMaHDN);
            groupBox2.Controls.Add(cbNCC);
            groupBox2.Controls.Add(cbNV);
            groupBox2.Location = new Point(6, 94);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(448, 273);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "HÓA ĐƠN";
            // 
            // mskNgayNhap
            // 
            mskNgayNhap.Location = new Point(179, 185);
            mskNgayNhap.Mask = "00/00/0000";
            mskNgayNhap.Name = "mskNgayNhap";
            mskNgayNhap.Size = new Size(263, 27);
            mskNgayNhap.TabIndex = 24;
            mskNgayNhap.ValidatingType = typeof(DateTime);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 188);
            label1.Name = "label1";
            label1.Size = new Size(81, 20);
            label1.TabIndex = 23;
            label1.Text = "Ngày nhập";
            // 
            // lbMaNCC
            // 
            lbMaNCC.AutoSize = true;
            lbMaNCC.Font = new Font("Segoe UI", 8F);
            lbMaNCC.ForeColor = SystemColors.Highlight;
            lbMaNCC.Location = new Point(179, 163);
            lbMaNCC.Name = "lbMaNCC";
            lbMaNCC.Size = new Size(0, 19);
            lbMaNCC.TabIndex = 20;
            // 
            // lbMaNV
            // 
            lbMaNV.AutoSize = true;
            lbMaNV.Font = new Font("Segoe UI", 8F);
            lbMaNV.ForeColor = SystemColors.Highlight;
            lbMaNV.Location = new Point(179, 110);
            lbMaNV.Name = "lbMaNV";
            lbMaNV.Size = new Size(0, 19);
            lbMaNV.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(27, 221);
            label8.Name = "label8";
            label8.Size = new Size(72, 20);
            label8.TabIndex = 18;
            label8.Text = "Tổng tiền";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(27, 135);
            label6.Name = "label6";
            label6.Size = new Size(100, 20);
            label6.TabIndex = 16;
            label6.Text = "Nhà cung cấp";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(27, 82);
            label5.Name = "label5";
            label5.Size = new Size(75, 20);
            label5.TabIndex = 15;
            label5.Text = "Nhân viên";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 49);
            label4.Name = "label4";
            label4.Size = new Size(126, 20);
            label4.TabIndex = 14;
            label4.Text = "Mã hóa đơn nhập";
            // 
            // txtTongTien
            // 
            txtTongTien.Location = new Point(179, 218);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.Size = new Size(263, 27);
            txtTongTien.TabIndex = 7;
            txtTongTien.TextChanged += txtTongTien_TextChanged;
            // 
            // txtMaHDN
            // 
            txtMaHDN.Location = new Point(179, 46);
            txtMaHDN.Name = "txtMaHDN";
            txtMaHDN.Size = new Size(263, 27);
            txtMaHDN.TabIndex = 1;
            txtMaHDN.TextChanged += txtMaHDN_TextChanged;
            // 
            // cbNCC
            // 
            cbNCC.FormattingEnabled = true;
            cbNCC.Location = new Point(179, 132);
            cbNCC.Name = "cbNCC";
            cbNCC.Size = new Size(263, 28);
            cbNCC.TabIndex = 5;
            cbNCC.TextChanged += cbNCC_TextChanged;
            // 
            // cbNV
            // 
            cbNV.FormattingEnabled = true;
            cbNV.Location = new Point(179, 79);
            cbNV.Name = "cbNV";
            cbNV.Size = new Size(263, 28);
            cbNV.TabIndex = 4;
            cbNV.TextChanged += cbNV_TextChanged;
            // 
            // lbTitle
            // 
            lbTitle.AutoSize = true;
            lbTitle.Font = new Font("Segoe UI", 22F);
            lbTitle.Location = new Point(65, 39);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(327, 50);
            lbTitle.TabIndex = 3;
            lbTitle.Text = "Thông tin hóa đơn";
            // 
            // panelChucNang
            // 
            panelChucNang.Controls.Add(btnPDF);
            panelChucNang.Controls.Add(btnExcel);
            panelChucNang.Controls.Add(btnHuy);
            panelChucNang.Controls.Add(btnLuu);
            panelChucNang.Controls.Add(btnXoa);
            panelChucNang.Controls.Add(btnSua);
            panelChucNang.Dock = DockStyle.Top;
            panelChucNang.Location = new Point(798, 502);
            panelChucNang.Name = "panelChucNang";
            panelChucNang.Size = new Size(826, 61);
            panelChucNang.TabIndex = 26;
            // 
            // btnPDF
            // 
            btnPDF.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPDF.Image = (Image)resources.GetObject("btnPDF.Image");
            btnPDF.Location = new Point(698, 5);
            btnPDF.Name = "btnPDF";
            btnPDF.Size = new Size(50, 50);
            btnPDF.TabIndex = 18;
            btnPDF.UseVisualStyleBackColor = true;
            btnPDF.Click += btnPDF_Click;
            // 
            // btnExcel
            // 
            btnExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExcel.Image = (Image)resources.GetObject("btnExcel.Image");
            btnExcel.Location = new Point(754, 5);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(50, 50);
            btnExcel.TabIndex = 17;
            btnExcel.UseVisualStyleBackColor = true;
            btnExcel.Click += btnExcel_Click;
            // 
            // btnHuy
            // 
            btnHuy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHuy.Image = (Image)resources.GetObject("btnHuy.Image");
            btnHuy.Location = new Point(530, 5);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(50, 50);
            btnHuy.TabIndex = 16;
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLuu.Image = (Image)resources.GetObject("btnLuu.Image");
            btnLuu.Location = new Point(474, 5);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(50, 50);
            btnLuu.TabIndex = 15;
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXoa.Image = (Image)resources.GetObject("btnXoa.Image");
            btnXoa.Location = new Point(642, 5);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(50, 50);
            btnXoa.TabIndex = 13;
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSua.Image = (Image)resources.GetObject("btnSua.Image");
            btnSua.Location = new Point(586, 5);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(50, 50);
            btnSua.TabIndex = 14;
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(dgvChiTietHDN);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(798, 563);
            panel3.Name = "panel3";
            panel3.Size = new Size(826, 372);
            panel3.TabIndex = 27;
            // 
            // dgvChiTietHDN
            // 
            dgvChiTietHDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvChiTietHDN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietHDN.BackgroundColor = SystemColors.ButtonHighlight;
            dgvChiTietHDN.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTietHDN.Location = new Point(6, 3);
            dgvChiTietHDN.MultiSelect = false;
            dgvChiTietHDN.Name = "dgvChiTietHDN";
            dgvChiTietHDN.ReadOnly = true;
            dgvChiTietHDN.RowHeadersWidth = 51;
            dgvChiTietHDN.Size = new Size(804, 354);
            dgvChiTietHDN.TabIndex = 0;
            dgvChiTietHDN.CellClick += dgvChiTietHDN_CellClick;
            // 
            // UsHDN
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel3);
            Controls.Add(panelChucNang);
            Controls.Add(panelThongTin);
            Controls.Add(panel1);
            Margin = new Padding(2);
            Name = "UsHDN";
            Size = new Size(1624, 935);
            Load += UsHDN_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHDN).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panelThongTin.ResumeLayout(false);
            panelThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            panelChucNang.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHDN).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvHDN;
        private GroupBox groupBox1;
        private TextBox txtTimkiem;
        private ComboBox cbTimkiem;
        private Panel panel1;
        private Panel panelThongTin;
        private GroupBox groupBox3;
        private Label lbMaHang;
        private Label label11;
        private Label label9;
        private Label label3;
        private Label label2;
        private TextBox txtThanhTien;
        private TextBox txtSoLuong;
        private TextBox txtDonGiaNhap;
        private ComboBox cbMaHang;
        private GroupBox groupBox2;
        private MaskedTextBox mskNgayNhap;
        private Label label1;
        private Label lbMaNCC;
        private Label lbMaNV;
        private Label label8;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox txtTongTien;
        private TextBox txtMaHDN;
        private ComboBox cbNCC;
        private ComboBox cbNV;
        private Label lbTitle;
        private Panel panelChucNang;
        private Panel panel3;
        private DataGridView dgvChiTietHDN;
        private PictureBox pictureBox2;
        private Button btnExcel;
        private Button btnHuy;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnPDF;
    }
}
