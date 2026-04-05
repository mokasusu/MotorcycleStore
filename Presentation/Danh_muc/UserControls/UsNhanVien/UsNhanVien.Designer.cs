namespace Quan_ly_ban_xe_may_2025
{
    partial class UsNhanVien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UsNhanVien));
            dataGridViewNhanVien = new DataGridView();
            groupBox1 = new GroupBox();
            txtTimKiem = new TextBox();
            cbTieuChiTimKiem = new ComboBox();
            gbChucnang = new GroupBox();
            btnXuatExcel = new Button();
            btnSua = new Button();
            btnXoaNV = new Button();
            btnThemNV = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNhanVien).BeginInit();
            groupBox1.SuspendLayout();
            gbChucnang.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewNhanVien
            // 
            dataGridViewNhanVien.AllowUserToAddRows = false;
            dataGridViewNhanVien.AllowUserToDeleteRows = false;
            dataGridViewNhanVien.AllowUserToOrderColumns = true;
            dataGridViewNhanVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewNhanVien.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewNhanVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewNhanVien.ColumnHeadersHeight = 40;
            dataGridViewNhanVien.Location = new Point(17, 183);
            dataGridViewNhanVien.Margin = new Padding(4);
            dataGridViewNhanVien.Name = "dataGridViewNhanVien";
            dataGridViewNhanVien.ReadOnly = true;
            dataGridViewNhanVien.RowHeadersWidth = 51;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewNhanVien.RowsDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewNhanVien.Size = new Size(1665, 606);
            dataGridViewNhanVien.TabIndex = 13;
            dataGridViewNhanVien.CellFormatting += dataGridViewNhanVien_CellFormatting;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox1.BackColor = SystemColors.ControlLightLight;
            groupBox1.Controls.Add(txtTimKiem);
            groupBox1.Controls.Add(cbTieuChiTimKiem);
            groupBox1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(763, 17);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(919, 159);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tìm kiếm";
            // 
            // txtTimKiem
            // 
            txtTimKiem.BackColor = SystemColors.Window;
            txtTimKiem.Font = new Font("Microsoft Sans Serif", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTimKiem.Location = new Point(371, 68);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(434, 34);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // cbTieuChiTimKiem
            // 
            cbTieuChiTimKiem.BackColor = SystemColors.Window;
            cbTieuChiTimKiem.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTieuChiTimKiem.Font = new Font("Microsoft Sans Serif", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbTieuChiTimKiem.FormattingEnabled = true;
            cbTieuChiTimKiem.Items.AddRange(new object[] { "Mã NV", "Tên NV", "Giới tính", "Ngày sinh", "Điện thoại", "Địa chỉ", "Mã CV", "Tên CV", "Lương" });
            cbTieuChiTimKiem.Location = new Point(116, 65);
            cbTieuChiTimKiem.Name = "cbTieuChiTimKiem";
            cbTieuChiTimKiem.Size = new Size(249, 37);
            cbTieuChiTimKiem.TabIndex = 0;
            cbTieuChiTimKiem.SelectedIndexChanged += cbTieuChiTimKiem_SelectedIndexChanged;
            // 
            // gbChucnang
            // 
            gbChucnang.BackColor = Color.White;
            gbChucnang.Controls.Add(btnXuatExcel);
            gbChucnang.Controls.Add(btnSua);
            gbChucnang.Controls.Add(btnXoaNV);
            gbChucnang.Controls.Add(btnThemNV);
            gbChucnang.FlatStyle = FlatStyle.Flat;
            gbChucnang.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbChucnang.ForeColor = Color.Black;
            gbChucnang.Location = new Point(17, 17);
            gbChucnang.Name = "gbChucnang";
            gbChucnang.Size = new Size(740, 159);
            gbChucnang.TabIndex = 11;
            gbChucnang.TabStop = false;
            gbChucnang.Text = "Chức năng";
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.FlatStyle = FlatStyle.Flat;
            btnXuatExcel.ForeColor = Color.Black;
            btnXuatExcel.Image = (Image)resources.GetObject("btnXuatExcel.Image");
            btnXuatExcel.ImageAlign = ContentAlignment.TopCenter;
            btnXuatExcel.Location = new Point(353, 23);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(99, 107);
            btnXuatExcel.TabIndex = 3;
            btnXuatExcel.Text = "Xuất excel";
            btnXuatExcel.TextAlign = ContentAlignment.BottomCenter;
            btnXuatExcel.TextImageRelation = TextImageRelation.ImageAboveText;
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // 
            // btnSua
            // 
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = Color.Black;
            btnSua.Image = (Image)resources.GetObject("btnSua.Image");
            btnSua.ImageAlign = ContentAlignment.TopCenter;
            btnSua.Location = new Point(248, 23);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(99, 107);
            btnSua.TabIndex = 2;
            btnSua.Text = "Sửa";
            btnSua.TextAlign = ContentAlignment.BottomCenter;
            btnSua.TextImageRelation = TextImageRelation.ImageAboveText;
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoaNV
            // 
            btnXoaNV.FlatStyle = FlatStyle.Flat;
            btnXoaNV.ForeColor = Color.Black;
            btnXoaNV.Image = (Image)resources.GetObject("btnXoaNV.Image");
            btnXoaNV.ImageAlign = ContentAlignment.TopCenter;
            btnXoaNV.Location = new Point(134, 23);
            btnXoaNV.Name = "btnXoaNV";
            btnXoaNV.Size = new Size(99, 107);
            btnXoaNV.TabIndex = 1;
            btnXoaNV.Text = "Xóa";
            btnXoaNV.TextAlign = ContentAlignment.BottomCenter;
            btnXoaNV.TextImageRelation = TextImageRelation.ImageAboveText;
            btnXoaNV.UseVisualStyleBackColor = true;
            btnXoaNV.Click += btnXoaNV_Click;
            // 
            // btnThemNV
            // 
            btnThemNV.FlatStyle = FlatStyle.Flat;
            btnThemNV.ForeColor = Color.Black;
            btnThemNV.Image = (Image)resources.GetObject("btnThemNV.Image");
            btnThemNV.ImageAlign = ContentAlignment.TopCenter;
            btnThemNV.Location = new Point(17, 23);
            btnThemNV.Name = "btnThemNV";
            btnThemNV.Size = new Size(99, 107);
            btnThemNV.TabIndex = 0;
            btnThemNV.Text = "Thêm";
            btnThemNV.TextAlign = ContentAlignment.BottomCenter;
            btnThemNV.TextImageRelation = TextImageRelation.ImageAboveText;
            btnThemNV.UseVisualStyleBackColor = true;
            btnThemNV.Click += btnThemNV_Click;
            // 
            // UsNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = SystemColors.Control;
            Controls.Add(dataGridViewNhanVien);
            Controls.Add(groupBox1);
            Controls.Add(gbChucnang);
            Margin = new Padding(4);
            Name = "UsNhanVien";
            Size = new Size(1700, 976);
            Load += UsNhanVien_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewNhanVien).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            gbChucnang.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewNhanVien;
        private GroupBox groupBox1;
        private TextBox txtTimKiem;
        private ComboBox cbTieuChiTimKiem;
        private GroupBox gbChucnang;
        private Button btnXuatExcel;
        private Button btnSua;
        private Button btnXoaNV;
        private Button btnThemNV;
    }
}
