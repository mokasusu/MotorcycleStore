namespace Quan_ly_ban_xe_may_2025
{
    partial class UsNcc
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UsNcc));
            dataGridViewNCC = new DataGridView();
            groupBox1 = new GroupBox();
            txtTimKiem = new TextBox();
            cbbTimKiem = new ComboBox();
            gbChucnang = new GroupBox();
            button3 = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThem = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNCC).BeginInit();
            groupBox1.SuspendLayout();
            gbChucnang.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewNCC
            // 
            dataGridViewNCC.AllowUserToAddRows = false;
            dataGridViewNCC.AllowUserToDeleteRows = false;
            dataGridViewNCC.AllowUserToResizeColumns = false;
            dataGridViewNCC.AllowUserToResizeRows = false;
            dataGridViewNCC.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewNCC.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewNCC.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            dataGridViewNCC.BackgroundColor = SystemColors.ButtonFace;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewNCC.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewNCC.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNCC.GridColor = Color.FromArgb(64, 64, 64);
            dataGridViewNCC.Location = new Point(17, 175);
            dataGridViewNCC.Name = "dataGridViewNCC";
            dataGridViewNCC.ReadOnly = true;
            dataGridViewNCC.RowHeadersWidth = 51;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewNCC.RowsDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewNCC.Size = new Size(1486, 614);
            dataGridViewNCC.TabIndex = 14;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(txtTimKiem);
            groupBox1.Controls.Add(cbbTimKiem);
            groupBox1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(654, 17);
            groupBox1.Margin = new Padding(2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2);
            groupBox1.Size = new Size(849, 143);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tìm kiếm";
            // 
            // txtTimKiem
            // 
            txtTimKiem.BackColor = SystemColors.Window;
            txtTimKiem.Font = new Font("Microsoft Sans Serif", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTimKiem.Location = new Point(340, 54);
            txtTimKiem.Margin = new Padding(2);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(367, 34);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // cbbTimKiem
            // 
            cbbTimKiem.BackColor = SystemColors.Info;
            cbbTimKiem.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbTimKiem.Font = new Font("Microsoft Sans Serif", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbbTimKiem.FormattingEnabled = true;
            cbbTimKiem.Items.AddRange(new object[] { "Mã NCC", "Tên NCC", "Địa chỉ", "Điện thoại" });
            cbbTimKiem.Location = new Point(94, 51);
            cbbTimKiem.Margin = new Padding(2);
            cbbTimKiem.Name = "cbbTimKiem";
            cbbTimKiem.Size = new Size(242, 37);
            cbbTimKiem.TabIndex = 0;
            cbbTimKiem.SelectedIndexChanged += cbbTimKiem_SelectedIndexChanged_1;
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
            gbChucnang.Margin = new Padding(2);
            gbChucnang.Name = "gbChucnang";
            gbChucnang.Padding = new Padding(2);
            gbChucnang.Size = new Size(633, 143);
            gbChucnang.TabIndex = 12;
            gbChucnang.TabStop = false;
            gbChucnang.Text = "Chức năng";
            // 
            // button3
            // 
            button3.ForeColor = Color.Black;
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.ImageAlign = ContentAlignment.TopCenter;
            button3.Location = new Point(375, 21);
            button3.Margin = new Padding(2);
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
            btnSua.Location = new Point(262, 21);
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
            btnXoa.ForeColor = Color.Black;
            btnXoa.Image = (Image)resources.GetObject("btnXoa.Image");
            btnXoa.ImageAlign = ContentAlignment.TopCenter;
            btnXoa.Location = new Point(148, 21);
            btnXoa.Margin = new Padding(2);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(99, 107);
            btnXoa.TabIndex = 1;
            btnXoa.Text = "Xóa";
            btnXoa.TextAlign = ContentAlignment.BottomCenter;
            btnXoa.TextImageRelation = TextImageRelation.ImageAboveText;
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click_1;
            // 
            // btnThem
            // 
            btnThem.ForeColor = Color.Black;
            btnThem.Image = (Image)resources.GetObject("btnThem.Image");
            btnThem.ImageAlign = ContentAlignment.TopCenter;
            btnThem.Location = new Point(36, 21);
            btnThem.Margin = new Padding(2);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(99, 107);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.TextAlign = ContentAlignment.BottomCenter;
            btnThem.TextImageRelation = TextImageRelation.ImageAboveText;
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click_1;
            // 
            // UsNcc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(dataGridViewNCC);
            Controls.Add(groupBox1);
            Controls.Add(gbChucnang);
            Margin = new Padding(2);
            Name = "UsNcc";
            Size = new Size(1523, 811);
            Load += UsNcc_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewNCC).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            gbChucnang.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewNCC;
        private GroupBox groupBox1;
        private TextBox txtTimKiem;
        private ComboBox cbbTimKiem;
        private GroupBox gbChucnang;
        private Button button3;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThem;
    }
}
