namespace Quan_ly_ban_xe_may_2025
{
    partial class UsKhachHang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UsKhachHang));
            dataGridViewKhachHang = new DataGridView();
            groupBox1 = new GroupBox();
            txtTimKiem = new TextBox();
            cbTieuChiTimKiem = new ComboBox();
            gbChucnang = new GroupBox();
            button3 = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThem = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewKhachHang).BeginInit();
            groupBox1.SuspendLayout();
            gbChucnang.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewKhachHang
            // 
            dataGridViewKhachHang.AllowUserToAddRows = false;
            dataGridViewKhachHang.AllowUserToDeleteRows = false;
            dataGridViewKhachHang.AllowUserToResizeColumns = false;
            dataGridViewKhachHang.AllowUserToResizeRows = false;
            dataGridViewKhachHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewKhachHang.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewKhachHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewKhachHang.ColumnHeadersHeight = 40;
            dataGridViewKhachHang.Location = new Point(17, 197);
            dataGridViewKhachHang.Margin = new Padding(4);
            dataGridViewKhachHang.Name = "dataGridViewKhachHang";
            dataGridViewKhachHang.ReadOnly = true;
            dataGridViewKhachHang.RowHeadersWidth = 51;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewKhachHang.RowsDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewKhachHang.Size = new Size(1442, 995);
            dataGridViewKhachHang.TabIndex = 13;
            dataGridViewKhachHang.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox1.BackColor = SystemColors.ControlLightLight;
            groupBox1.Controls.Add(txtTimKiem);
            groupBox1.Controls.Add(cbTieuChiTimKiem);
            groupBox1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(667, 17);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(792, 161);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tìm kiếm";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiem.BackColor = SystemColors.Window;
            txtTimKiem.Font = new Font("Arial Narrow", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTimKiem.Location = new Point(310, 61);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(415, 35);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // cbTieuChiTimKiem
            // 
            cbTieuChiTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cbTieuChiTimKiem.BackColor = SystemColors.Window;
            cbTieuChiTimKiem.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTieuChiTimKiem.Font = new Font("Arial", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbTieuChiTimKiem.FormattingEnabled = true;
            cbTieuChiTimKiem.Items.AddRange(new object[] { "Mã KH", "Tên KH", "Địa chỉ", "Điện thoại" });
            cbTieuChiTimKiem.Location = new Point(53, 63);
            cbTieuChiTimKiem.Name = "cbTieuChiTimKiem";
            cbTieuChiTimKiem.Size = new Size(251, 35);
            cbTieuChiTimKiem.TabIndex = 0;
            cbTieuChiTimKiem.SelectedIndexChanged += cbTieuChiTimKiem_SelectedIndexChanged;
            // 
            // gbChucnang
            // 
            gbChucnang.BackColor = Color.White;
            gbChucnang.Controls.Add(button3);
            gbChucnang.Controls.Add(btnSua);
            gbChucnang.Controls.Add(btnXoa);
            gbChucnang.Controls.Add(btnThem);
            gbChucnang.FlatStyle = FlatStyle.Flat;
            gbChucnang.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbChucnang.ForeColor = Color.Black;
            gbChucnang.Location = new Point(17, 17);
            gbChucnang.Name = "gbChucnang";
            gbChucnang.Size = new Size(644, 161);
            gbChucnang.TabIndex = 11;
            gbChucnang.TabStop = false;
            gbChucnang.Text = "Chức năng";
            // 
            // button3
            // 
            button3.ForeColor = Color.Black;
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.ImageAlign = ContentAlignment.TopCenter;
            button3.Location = new Point(379, 34);
            button3.Name = "button3";
            button3.Size = new Size(99, 107);
            button3.TabIndex = 3;
            button3.Text = "Xuất excel";
            button3.TextAlign = ContentAlignment.BottomCenter;
            button3.TextImageRelation = TextImageRelation.ImageAboveText;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // btnSua
            // 
            btnSua.ForeColor = Color.Black;
            btnSua.Image = (Image)resources.GetObject("btnSua.Image");
            btnSua.ImageAlign = ContentAlignment.TopCenter;
            btnSua.Location = new Point(265, 34);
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
            btnXoa.ForeColor = Color.Black;
            btnXoa.Image = (Image)resources.GetObject("btnXoa.Image");
            btnXoa.ImageAlign = ContentAlignment.TopCenter;
            btnXoa.Location = new Point(150, 34);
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
            btnThem.ForeColor = Color.Black;
            btnThem.Image = (Image)resources.GetObject("btnThem.Image");
            btnThem.ImageAlign = ContentAlignment.TopCenter;
            btnThem.Location = new Point(36, 34);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(99, 107);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.TextAlign = ContentAlignment.BottomCenter;
            btnThem.TextImageRelation = TextImageRelation.ImageAboveText;
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // UsKhachHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(dataGridViewKhachHang);
            Controls.Add(groupBox1);
            Controls.Add(gbChucnang);
            Name = "UsKhachHang";
            Size = new Size(1482, 1216);
            Load += UsKhachHang_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewKhachHang).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            gbChucnang.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewKhachHang;
        private GroupBox groupBox1;
        private TextBox txtTimKiem;
        private ComboBox cbTieuChiTimKiem;
        private GroupBox gbChucnang;
        private Button button3;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThem;
    }
}
