namespace Quan_ly_ban_xe_may_2025.Views
{
    partial class UsHang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UsHang));
            dataGridViewDMHang = new DataGridView();
            groupBox1 = new GroupBox();
            txtTimKiem = new TextBox();
            cbTieuChiTimKiem = new ComboBox();
            gbChucnang = new GroupBox();
            btnXemHang = new Button();
            btnExcelHang = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThem = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDMHang).BeginInit();
            groupBox1.SuspendLayout();
            gbChucnang.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewDMHang
            // 
            dataGridViewDMHang.AllowUserToAddRows = false;
            dataGridViewDMHang.AllowUserToDeleteRows = false;
            dataGridViewDMHang.AllowUserToResizeColumns = false;
            dataGridViewDMHang.AllowUserToResizeRows = false;
            dataGridViewDMHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewDMHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewDMHang.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewDMHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewDMHang.ColumnHeadersHeight = 100;
            dataGridViewDMHang.Location = new Point(17, 194);
            dataGridViewDMHang.Name = "dataGridViewDMHang";
            dataGridViewDMHang.ReadOnly = true;
            dataGridViewDMHang.RowHeadersWidth = 51;
            dataGridViewCellStyle2.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewDMHang.RowsDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewDMHang.Size = new Size(1460, 594);
            dataGridViewDMHang.TabIndex = 16;
            dataGridViewDMHang.CellFormatting += dataGridViewDMHang_CellFormatting;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox1.BackColor = SystemColors.ControlLightLight;
            groupBox1.Controls.Add(txtTimKiem);
            groupBox1.Controls.Add(cbTieuChiTimKiem);
            groupBox1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(719, 17);
            groupBox1.Margin = new Padding(2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2);
            groupBox1.Size = new Size(743, 161);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tìm kiếm";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiem.BackColor = SystemColors.Window;
            txtTimKiem.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTimKiem.Location = new Point(311, 63);
            txtTimKiem.Margin = new Padding(2);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(406, 35);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // cbTieuChiTimKiem
            // 
            cbTieuChiTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cbTieuChiTimKiem.BackColor = SystemColors.Info;
            cbTieuChiTimKiem.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTieuChiTimKiem.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbTieuChiTimKiem.FormattingEnabled = true;
            cbTieuChiTimKiem.Items.AddRange(new object[] { "Mã hàng", "Tên hàng", "Năm sản xuất", "Phân khối", "Số lượng", "Đơn giá bán", "Đơn giá nhập", "Thời gian bảo hành" });
            cbTieuChiTimKiem.Location = new Point(72, 63);
            cbTieuChiTimKiem.Margin = new Padding(2);
            cbTieuChiTimKiem.Name = "cbTieuChiTimKiem";
            cbTieuChiTimKiem.Size = new Size(235, 35);
            cbTieuChiTimKiem.TabIndex = 0;
            cbTieuChiTimKiem.SelectedIndexChanged += cbTieuChiTimKiem_SelectedIndexChanged;
            // 
            // gbChucnang
            // 
            gbChucnang.BackColor = Color.White;
            gbChucnang.Controls.Add(btnXemHang);
            gbChucnang.Controls.Add(btnExcelHang);
            gbChucnang.Controls.Add(btnSua);
            gbChucnang.Controls.Add(btnXoa);
            gbChucnang.Controls.Add(btnThem);
            gbChucnang.FlatStyle = FlatStyle.Flat;
            gbChucnang.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbChucnang.ForeColor = Color.Black;
            gbChucnang.Location = new Point(17, 17);
            gbChucnang.Margin = new Padding(2);
            gbChucnang.Name = "gbChucnang";
            gbChucnang.Padding = new Padding(2);
            gbChucnang.Size = new Size(698, 161);
            gbChucnang.TabIndex = 14;
            gbChucnang.TabStop = false;
            gbChucnang.Text = "Chức năng";
            // 
            // btnXemHang
            // 
            btnXemHang.FlatStyle = FlatStyle.Flat;
            btnXemHang.ForeColor = Color.Black;
            btnXemHang.Image = (Image)resources.GetObject("btnXemHang.Image");
            btnXemHang.ImageAlign = ContentAlignment.TopCenter;
            btnXemHang.Location = new Point(351, 32);
            btnXemHang.Margin = new Padding(2);
            btnXemHang.Name = "btnXemHang";
            btnXemHang.Size = new Size(99, 107);
            btnXemHang.TabIndex = 4;
            btnXemHang.Text = "Xem chi tiết";
            btnXemHang.TextAlign = ContentAlignment.BottomCenter;
            btnXemHang.TextImageRelation = TextImageRelation.ImageAboveText;
            btnXemHang.UseVisualStyleBackColor = true;
            btnXemHang.Click += btnXemHang_Click;
            // 
            // btnExcelHang
            // 
            btnExcelHang.FlatStyle = FlatStyle.Flat;
            btnExcelHang.ForeColor = Color.Black;
            btnExcelHang.Image = (Image)resources.GetObject("btnExcelHang.Image");
            btnExcelHang.ImageAlign = ContentAlignment.TopCenter;
            btnExcelHang.Location = new Point(454, 32);
            btnExcelHang.Margin = new Padding(2);
            btnExcelHang.Name = "btnExcelHang";
            btnExcelHang.Size = new Size(99, 107);
            btnExcelHang.TabIndex = 3;
            btnExcelHang.Text = "Xuất excel";
            btnExcelHang.TextAlign = ContentAlignment.BottomCenter;
            btnExcelHang.TextImageRelation = TextImageRelation.ImageAboveText;
            btnExcelHang.UseVisualStyleBackColor = true;
            btnExcelHang.Click += btnExcelHang_Click;
            // 
            // btnSua
            // 
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = Color.Black;
            btnSua.Image = (Image)resources.GetObject("btnSua.Image");
            btnSua.ImageAlign = ContentAlignment.TopCenter;
            btnSua.Location = new Point(248, 32);
            btnSua.Margin = new Padding(2);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(99, 107);
            btnSua.TabIndex = 2;
            btnSua.Text = "Sửa";
            btnSua.TextAlign = ContentAlignment.BottomCenter;
            btnSua.TextImageRelation = TextImageRelation.ImageAboveText;
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = Color.Black;
            btnXoa.Image = (Image)resources.GetObject("btnXoa.Image");
            btnXoa.ImageAlign = ContentAlignment.TopCenter;
            btnXoa.Location = new Point(135, 32);
            btnXoa.Margin = new Padding(2);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(99, 107);
            btnXoa.TabIndex = 1;
            btnXoa.Text = "Xóa";
            btnXoa.TextAlign = ContentAlignment.BottomCenter;
            btnXoa.TextImageRelation = TextImageRelation.ImageAboveText;
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThem
            // 
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = Color.Black;
            btnThem.Image = (Image)resources.GetObject("btnThem.Image");
            btnThem.ImageAlign = ContentAlignment.TopCenter;
            btnThem.Location = new Point(23, 32);
            btnThem.Margin = new Padding(2);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(99, 107);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.TextAlign = ContentAlignment.BottomCenter;
            btnThem.TextImageRelation = TextImageRelation.ImageAboveText;
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // UsHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dataGridViewDMHang);
            Controls.Add(groupBox1);
            Controls.Add(gbChucnang);
            Margin = new Padding(2);
            Name = "UsHang";
            Size = new Size(1480, 811);
            Load += UsHang_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewDMHang).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            gbChucnang.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewDMHang;
        private GroupBox groupBox1;
        private TextBox txtTimKiem;
        private ComboBox cbTieuChiTimKiem;
        private GroupBox gbChucnang;
        private Button btnXemHang;
        private Button btnExcelHang;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThem;
    }
}
