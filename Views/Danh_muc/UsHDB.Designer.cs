namespace Quan_ly_ban_xe_may_2025.Views
{
    partial class UsHDB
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UsHDB));
            groupBox1 = new GroupBox();
            txtTimkiem = new TextBox();
            cbTimkiem = new ComboBox();
            dgvHDB = new DataGridView();
            panel1 = new Panel();
            panelThongTin = new Panel();
            groupBox3 = new GroupBox();
            lbMaHang = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtThanhTien = new TextBox();
            txtGiamGia = new TextBox();
            txtSoLuong = new TextBox();
            txtDonGiaBan = new TextBox();
            cbMaHang = new ComboBox();
            groupBox2 = new GroupBox();
            mskNgayBan = new MaskedTextBox();
            label1 = new Label();
            lbMaKH = new Label();
            lbMaNV = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            txtTongTien = new TextBox();
            txtThue = new TextBox();
            txtMaHDB = new TextBox();
            cbKH = new ComboBox();
            cbNV = new ComboBox();
            lbTitle = new Label();
            pictureBox1 = new PictureBox();
            btnSua = new Button();
            btnXoa = new Button();
            dgvChiTietHDB = new DataGridView();
            panelChucNang = new Panel();
            btnPDF = new Button();
            btnExcel = new Button();
            btnHuy = new Button();
            btnLuu = new Button();
            panel3 = new Panel();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHDB).BeginInit();
            panel1.SuspendLayout();
            panelThongTin.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHDB).BeginInit();
            panelChucNang.SuspendLayout();
            panel3.SuspendLayout();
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
            groupBox1.Size = new Size(776, 72);
            groupBox1.TabIndex = 21;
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
            txtTimkiem.TextChanged += txtTimkiemHang_TextChanged;
            txtTimkiem.KeyPress += txtTimkiemHang_KeyPress;
            // 
            // cbTimkiem
            // 
            cbTimkiem.BackColor = SystemColors.Info;
            cbTimkiem.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTimkiem.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbTimkiem.FormattingEnabled = true;
            cbTimkiem.Location = new Point(19, 23);
            cbTimkiem.Margin = new Padding(2);
            cbTimkiem.Name = "cbTimkiem";
            cbTimkiem.Size = new Size(205, 35);
            cbTimkiem.TabIndex = 0;
            // 
            // dgvHDB
            // 
            dgvHDB.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHDB.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHDB.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvHDB.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvHDB.ColumnHeadersHeight = 70;
            dgvHDB.Location = new Point(17, 94);
            dgvHDB.MultiSelect = false;
            dgvHDB.Name = "dgvHDB";
            dgvHDB.ReadOnly = true;
            dgvHDB.RowHeadersWidth = 51;
            dataGridViewCellStyle2.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvHDB.RowsDefaultCellStyle = dataGridViewCellStyle2;
            dgvHDB.Size = new Size(775, 826);
            dgvHDB.TabIndex = 22;
            dgvHDB.CellClick += dgvHDB_CellClick;
            // 
            // panel1
            // 
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(dgvHDB);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(798, 935);
            panel1.TabIndex = 23;
            // 
            // panelThongTin
            // 
            panelThongTin.Controls.Add(groupBox3);
            panelThongTin.Controls.Add(groupBox2);
            panelThongTin.Controls.Add(lbTitle);
            panelThongTin.Controls.Add(pictureBox1);
            panelThongTin.Dock = DockStyle.Top;
            panelThongTin.Location = new Point(798, 0);
            panelThongTin.Name = "panelThongTin";
            panelThongTin.Size = new Size(826, 502);
            panelThongTin.TabIndex = 24;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lbMaHang);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(label3);
            groupBox3.Controls.Add(label2);
            groupBox3.Controls.Add(txtThanhTien);
            groupBox3.Controls.Add(txtGiamGia);
            groupBox3.Controls.Add(txtSoLuong);
            groupBox3.Controls.Add(txtDonGiaBan);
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
            lbMaHang.Location = new Point(115, 58);
            lbMaHang.Name = "lbMaHang";
            lbMaHang.Size = new Size(0, 19);
            lbMaHang.TabIndex = 17;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(498, 80);
            label11.Name = "label11";
            label11.Size = new Size(78, 20);
            label11.TabIndex = 16;
            label11.Text = "Thành tiền";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(163, 80);
            label10.Name = "label10";
            label10.Size = new Size(69, 20);
            label10.TabIndex = 15;
            label10.Text = "Giảm giá";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(630, 30);
            label9.Name = "label9";
            label9.Size = new Size(67, 20);
            label9.TabIndex = 14;
            label9.Text = "số lượng";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(336, 30);
            label3.Name = "label3";
            label3.Size = new Size(91, 20);
            label3.TabIndex = 13;
            label3.Text = "Đơn giá bán";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 30);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 12;
            label2.Text = "Mã Hàng";
            // 
            // txtThanhTien
            // 
            txtThanhTien.Location = new Point(582, 77);
            txtThanhTien.Name = "txtThanhTien";
            txtThanhTien.Size = new Size(216, 27);
            txtThanhTien.TabIndex = 11;
            txtThanhTien.TextChanged += txtThanhTien_TextChanged;
            // 
            // txtGiamGia
            // 
            txtGiamGia.Location = new Point(238, 77);
            txtGiamGia.Name = "txtGiamGia";
            txtGiamGia.Size = new Size(180, 27);
            txtGiamGia.TabIndex = 10;
            txtGiamGia.TextChanged += txtGiamGia_TextChanged;
            txtGiamGia.KeyPress += txtGiamGia_KeyPress;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(703, 27);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(95, 27);
            txtSoLuong.TabIndex = 9;
            txtSoLuong.TextChanged += txtSoLuong_TextChanged;
            txtSoLuong.KeyPress += txtSoLuong_KeyPress;
            // 
            // txtDonGiaBan
            // 
            txtDonGiaBan.Location = new Point(433, 27);
            txtDonGiaBan.Name = "txtDonGiaBan";
            txtDonGiaBan.Size = new Size(180, 27);
            txtDonGiaBan.TabIndex = 8;
            txtDonGiaBan.TextChanged += txtDonGiaBan_TextChanged;
            txtDonGiaBan.KeyPress += txtDonGiaBan_KeyPress;
            // 
            // cbMaHang
            // 
            cbMaHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMaHang.FormattingEnabled = true;
            cbMaHang.Location = new Point(115, 27);
            cbMaHang.Name = "cbMaHang";
            cbMaHang.Size = new Size(204, 28);
            cbMaHang.TabIndex = 8;
            cbMaHang.TextChanged += cbMaHang_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(mskNgayBan);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(lbMaKH);
            groupBox2.Controls.Add(lbMaNV);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(txtTongTien);
            groupBox2.Controls.Add(txtThue);
            groupBox2.Controls.Add(txtMaHDB);
            groupBox2.Controls.Add(cbKH);
            groupBox2.Controls.Add(cbNV);
            groupBox2.Location = new Point(6, 94);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(448, 273);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "HÓA ĐƠN";
            // 
            // mskNgayBan
            // 
            mskNgayBan.Location = new Point(179, 174);
            mskNgayBan.Mask = "00/00/0000";
            mskNgayBan.Name = "mskNgayBan";
            mskNgayBan.Size = new Size(263, 27);
            mskNgayBan.TabIndex = 24;
            mskNgayBan.ValidatingType = typeof(DateTime);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 177);
            label1.Name = "label1";
            label1.Size = new Size(73, 20);
            label1.TabIndex = 23;
            label1.Text = "Ngày bán";
            // 
            // lbMaKH
            // 
            lbMaKH.AutoSize = true;
            lbMaKH.Font = new Font("Segoe UI", 8F);
            lbMaKH.ForeColor = SystemColors.Highlight;
            lbMaKH.Location = new Point(179, 152);
            lbMaKH.Name = "lbMaKH";
            lbMaKH.Size = new Size(0, 19);
            lbMaKH.TabIndex = 20;
            // 
            // lbMaNV
            // 
            lbMaNV.AutoSize = true;
            lbMaNV.Font = new Font("Segoe UI", 8F);
            lbMaNV.ForeColor = SystemColors.Highlight;
            lbMaNV.Location = new Point(179, 99);
            lbMaNV.Name = "lbMaNV";
            lbMaNV.Size = new Size(0, 19);
            lbMaNV.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(27, 243);
            label8.Name = "label8";
            label8.Size = new Size(72, 20);
            label8.TabIndex = 18;
            label8.Text = "Tổng tiền";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(27, 210);
            label7.Name = "label7";
            label7.Size = new Size(41, 20);
            label7.TabIndex = 17;
            label7.Text = "Thuế";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(27, 124);
            label6.Name = "label6";
            label6.Size = new Size(86, 20);
            label6.TabIndex = 16;
            label6.Text = "Khách hàng";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(27, 71);
            label5.Name = "label5";
            label5.Size = new Size(75, 20);
            label5.TabIndex = 15;
            label5.Text = "Nhân viên";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 38);
            label4.Name = "label4";
            label4.Size = new Size(118, 20);
            label4.TabIndex = 14;
            label4.Text = "Mã hóa đơn bán";
            // 
            // txtTongTien
            // 
            txtTongTien.Location = new Point(179, 240);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.Size = new Size(263, 27);
            txtTongTien.TabIndex = 7;
            txtTongTien.TextChanged += txtTongTien_TextChanged;
            // 
            // txtThue
            // 
            txtThue.Location = new Point(179, 207);
            txtThue.Name = "txtThue";
            txtThue.Size = new Size(263, 27);
            txtThue.TabIndex = 6;
            // 
            // txtMaHDB
            // 
            txtMaHDB.Location = new Point(179, 35);
            txtMaHDB.Name = "txtMaHDB";
            txtMaHDB.Size = new Size(263, 27);
            txtMaHDB.TabIndex = 1;
            txtMaHDB.TextChanged += txtMaHDB_TextChanged;
            // 
            // cbKH
            // 
            cbKH.FormattingEnabled = true;
            cbKH.Location = new Point(179, 121);
            cbKH.Name = "cbKH";
            cbKH.Size = new Size(263, 28);
            cbKH.TabIndex = 5;
            cbKH.TextChanged += cbKH_TextChanged;
            // 
            // cbNV
            // 
            cbNV.FormattingEnabled = true;
            cbNV.Location = new Point(179, 68);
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
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox1.BackColor = SystemColors.ButtonHighlight;
            pictureBox1.Location = new Point(460, 17);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(350, 350);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSua.Image = (Image)resources.GetObject("btnSua.Image");
            btnSua.Location = new Point(587, 8);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(50, 50);
            btnSua.TabIndex = 9;
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXoa.Image = (Image)resources.GetObject("btnXoa.Image");
            btnXoa.Location = new Point(643, 8);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(50, 50);
            btnXoa.TabIndex = 8;
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // dgvChiTietHDB
            // 
            dgvChiTietHDB.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvChiTietHDB.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietHDB.BackgroundColor = SystemColors.ButtonHighlight;
            dgvChiTietHDB.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTietHDB.Location = new Point(6, 3);
            dgvChiTietHDB.MultiSelect = false;
            dgvChiTietHDB.Name = "dgvChiTietHDB";
            dgvChiTietHDB.ReadOnly = true;
            dgvChiTietHDB.RowHeadersWidth = 51;
            dgvChiTietHDB.Size = new Size(804, 354);
            dgvChiTietHDB.TabIndex = 0;
            dgvChiTietHDB.CellClick += dgvChiTietHDB_CellClick;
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
            panelChucNang.TabIndex = 25;
            // 
            // btnPDF
            // 
            btnPDF.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPDF.Image = (Image)resources.GetObject("btnPDF.Image");
            btnPDF.Location = new Point(699, 8);
            btnPDF.Name = "btnPDF";
            btnPDF.Size = new Size(50, 50);
            btnPDF.TabIndex = 13;
            btnPDF.UseVisualStyleBackColor = true;
            btnPDF.Click += btnPDF_Click;
            // 
            // btnExcel
            // 
            btnExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExcel.Image = (Image)resources.GetObject("btnExcel.Image");
            btnExcel.Location = new Point(755, 6);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(50, 50);
            btnExcel.TabIndex = 12;
            btnExcel.UseVisualStyleBackColor = true;
            btnExcel.Click += btnExcel_Click;
            // 
            // btnHuy
            // 
            btnHuy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHuy.Image = (Image)resources.GetObject("btnHuy.Image");
            btnHuy.Location = new Point(531, 8);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(50, 50);
            btnHuy.TabIndex = 11;
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLuu.Image = (Image)resources.GetObject("btnLuu.Image");
            btnLuu.Location = new Point(475, 8);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(50, 50);
            btnLuu.TabIndex = 10;
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(dgvChiTietHDB);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(798, 563);
            panel3.Name = "panel3";
            panel3.Size = new Size(826, 372);
            panel3.TabIndex = 26;
            // 
            // UsHDB
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel3);
            Controls.Add(panelChucNang);
            Controls.Add(panelThongTin);
            Controls.Add(panel1);
            Margin = new Padding(2);
            Name = "UsHDB";
            Size = new Size(1624, 935);
            Load += UsHDB_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHDB).EndInit();
            panel1.ResumeLayout(false);
            panelThongTin.ResumeLayout(false);
            panelThongTin.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHDB).EndInit();
            panelChucNang.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox1;
        private TextBox txtTimkiem;
        private ComboBox cbTimkiem;
        private DataGridView dgvHDB;
        private Panel panel1;
        private Panel panelThongTin;
        private Label lbTitle;
        private PictureBox pictureBox1;
        private TextBox txtMaHDB;
        private DataGridView dgvChiTietHDB;
        private GroupBox groupBox2;
        private ComboBox cbKH;
        private ComboBox cbNV;
        private GroupBox groupBox3;
        private TextBox txtTongTien;
        private TextBox txtThue;
        private Label label3;
        private Label label2;
        private TextBox txtThanhTien;
        private TextBox txtGiamGia;
        private TextBox txtSoLuong;
        private TextBox txtDonGiaBan;
        private ComboBox cbMaHang;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label lbMaNV;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label lbMaKH;
        private Button btnSua;
        private Button btnXoa;
        private Label lbMaHang;
        private Panel panelChucNang;
        private Panel panel3;
        private Button btnHuy;
        private Button btnLuu;
        private Button btnExcel;
        private Label label1;
        private MaskedTextBox mskNgayBan;
        private Button btnPDF;
    }
}
