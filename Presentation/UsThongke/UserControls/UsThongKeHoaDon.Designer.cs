namespace Quan_ly_ban_xe_may_2025.Views.UsThongke
{
    partial class UsThongKeHoaDon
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UsThongKeHoaDon));
            dataGridViewThongKeHoaDon = new DataGridView();
            groupBox2 = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            txtGiaDen = new TextBox();
            txtGiaTu = new TextBox();
            groupBox1 = new GroupBox();
            label3 = new Label();
            label4 = new Label();
            dtpDen = new DateTimePicker();
            dtpTu = new DateTimePicker();
            groupBox3 = new GroupBox();
            label5 = new Label();
            btnXemChiTiet = new Button();
            groupBox4 = new GroupBox();
            cbTimKiem = new ComboBox();
            txtTimKiem = new TextBox();
            lbSoLuongHoaDon = new Label();
            lbTongTien = new Label();
            lbSoDon = new Label();
            lbTien = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewThongKeHoaDon).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewThongKeHoaDon
            // 
            dataGridViewThongKeHoaDon.AllowUserToDeleteRows = false;
            dataGridViewThongKeHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewThongKeHoaDon.BackgroundColor = SystemColors.Control;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewThongKeHoaDon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewThongKeHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewThongKeHoaDon.Location = new Point(3, 178);
            dataGridViewThongKeHoaDon.Name = "dataGridViewThongKeHoaDon";
            dataGridViewThongKeHoaDon.ReadOnly = true;
            dataGridViewThongKeHoaDon.RowHeadersWidth = 51;
            dataGridViewThongKeHoaDon.Size = new Size(1618, 438);
            dataGridViewThongKeHoaDon.TabIndex = 19;
            dataGridViewThongKeHoaDon.CellContentClick += dataGridViewThongKeSanPham_CellContentClick;
            dataGridViewThongKeHoaDon.CellFormatting += dataGridViewThongKeHoaDon_CellFormatting;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox2.BackColor = Color.White;
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(txtGiaDen);
            groupBox2.Controls.Add(txtGiaTu);
            groupBox2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(826, 90);
            groupBox2.Margin = new Padding(2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(2);
            groupBox2.Size = new Size(796, 83);
            groupBox2.TabIndex = 18;
            groupBox2.TabStop = false;
            groupBox2.Text = "Lọc theo giá";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(411, 50);
            label2.Name = "label2";
            label2.Size = new Size(35, 18);
            label2.TabIndex = 4;
            label2.Text = "Đến";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(37, 48);
            label1.Name = "label1";
            label1.Size = new Size(25, 18);
            label1.TabIndex = 4;
            label1.Text = "Từ";
            // 
            // txtGiaDen
            // 
            txtGiaDen.Location = new Point(507, 44);
            txtGiaDen.Name = "txtGiaDen";
            txtGiaDen.Size = new Size(247, 24);
            txtGiaDen.TabIndex = 1;
            txtGiaDen.TextChanged += txtGiaDen_TextChanged_1;
            txtGiaDen.KeyPress += txtGiaDen_KeyPress;
            // 
            // txtGiaTu
            // 
            txtGiaTu.Location = new Point(108, 44);
            txtGiaTu.Name = "txtGiaTu";
            txtGiaTu.Size = new Size(247, 24);
            txtGiaTu.TabIndex = 0;
            txtGiaTu.TextChanged += txtGiaTu_TextChanged;
            txtGiaTu.KeyPress += txtGiaTu_KeyPress;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(dtpDen);
            groupBox1.Controls.Add(dtpTu);
            groupBox1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(3, 90);
            groupBox1.Margin = new Padding(2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2);
            groupBox1.Size = new Size(818, 83);
            groupBox1.TabIndex = 19;
            groupBox1.TabStop = false;
            groupBox1.Text = "Lọc theo ngày";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(374, 40);
            label3.Name = "label3";
            label3.Size = new Size(35, 18);
            label3.TabIndex = 3;
            label3.Text = "Đến";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(22, 40);
            label4.Name = "label4";
            label4.Size = new Size(25, 18);
            label4.TabIndex = 2;
            label4.Text = "Từ";
            // 
            // dtpDen
            // 
            dtpDen.Format = DateTimePickerFormat.Custom;
            dtpDen.Location = new Point(520, 42);
            dtpDen.Name = "dtpDen";
            dtpDen.Size = new Size(198, 24);
            dtpDen.TabIndex = 1;
            dtpDen.ValueChanged += dtpDen_ValueChanged;
            // 
            // dtpTu
            // 
            dtpTu.Format = DateTimePickerFormat.Custom;
            dtpTu.Location = new Point(87, 42);
            dtpTu.Name = "dtpTu";
            dtpTu.Size = new Size(200, 24);
            dtpTu.TabIndex = 0;
            dtpTu.ValueChanged += dtpTu_ValueChanged;
            // 
            // groupBox3
            // 
            groupBox3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox3.BackColor = Color.White;
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(btnXemChiTiet);
            groupBox3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(3, 2);
            groupBox3.Margin = new Padding(2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(2);
            groupBox3.Size = new Size(665, 84);
            groupBox3.TabIndex = 20;
            groupBox3.TabStop = false;
            groupBox3.Text = "Chức năng";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(123, 65);
            label5.Name = "label5";
            label5.Size = new Size(85, 18);
            label5.TabIndex = 5;
            label5.Text = "Xem chi tiết";
            // 
            // btnXemChiTiet
            // 
            btnXemChiTiet.FlatStyle = FlatStyle.Flat;
            btnXemChiTiet.ForeColor = Color.Black;
            btnXemChiTiet.Image = (Image)resources.GetObject("btnXemChiTiet.Image");
            btnXemChiTiet.Location = new Point(102, 16);
            btnXemChiTiet.Margin = new Padding(2);
            btnXemChiTiet.Name = "btnXemChiTiet";
            btnXemChiTiet.Size = new Size(126, 47);
            btnXemChiTiet.TabIndex = 5;
            btnXemChiTiet.TextAlign = ContentAlignment.BottomCenter;
            btnXemChiTiet.TextImageRelation = TextImageRelation.ImageAboveText;
            btnXemChiTiet.UseVisualStyleBackColor = true;
            btnXemChiTiet.Click += btnXemHang_Click;
            // 
            // groupBox4
            // 
            groupBox4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox4.BackColor = Color.White;
            groupBox4.Controls.Add(cbTimKiem);
            groupBox4.Controls.Add(txtTimKiem);
            groupBox4.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(672, 2);
            groupBox4.Margin = new Padding(2);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(2);
            groupBox4.Size = new Size(950, 84);
            groupBox4.TabIndex = 15;
            groupBox4.TabStop = false;
            groupBox4.Text = "Tìm kiếm";
            // 
            // cbTimKiem
            // 
            cbTimKiem.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTimKiem.FormattingEnabled = true;
            cbTimKiem.Items.AddRange(new object[] { "Hóa đơn nhập", "Hóa đơn bán" });
            cbTimKiem.Location = new Point(105, 37);
            cbTimKiem.Name = "cbTimKiem";
            cbTimKiem.Size = new Size(182, 26);
            cbTimKiem.TabIndex = 2;
            cbTimKiem.SelectedIndexChanged += cbTimKiem_SelectedIndexChanged;
            // 
            // txtTimKiem
            // 
            txtTimKiem.BackColor = SystemColors.Window;
            txtTimKiem.Font = new Font("Microsoft Sans Serif", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTimKiem.Location = new Point(333, 31);
            txtTimKiem.Margin = new Padding(2);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(386, 34);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // lbSoLuongHoaDon
            // 
            lbSoLuongHoaDon.AutoSize = true;
            lbSoLuongHoaDon.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbSoLuongHoaDon.Location = new Point(127, 637);
            lbSoLuongHoaDon.Name = "lbSoLuongHoaDon";
            lbSoLuongHoaDon.Size = new Size(173, 25);
            lbSoLuongHoaDon.TabIndex = 21;
            lbSoLuongHoaDon.Text = "Số lượng hóa đơn: ";
            // 
            // lbTongTien
            // 
            lbTongTien.AutoSize = true;
            lbTongTien.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbTongTien.Location = new Point(863, 637);
            lbTongTien.Name = "lbTongTien";
            lbTongTien.Size = new Size(104, 25);
            lbTongTien.TabIndex = 22;
            lbTongTien.Text = "Tổng tiền: ";
            // 
            // lbSoDon
            // 
            lbSoDon.AutoSize = true;
            lbSoDon.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbSoDon.Location = new Point(291, 637);
            lbSoDon.Name = "lbSoDon";
            lbSoDon.Size = new Size(25, 25);
            lbSoDon.TabIndex = 23;
            lbSoDon.Text = "sl";
            // 
            // lbTien
            // 
            lbTien.AutoSize = true;
            lbTien.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbTien.Location = new Point(963, 637);
            lbTien.Name = "lbTien";
            lbTien.Size = new Size(22, 25);
            lbTien.TabIndex = 24;
            lbTien.Text = "$";
            // 
            // UsThongKeHoaDon
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lbTien);
            Controls.Add(lbSoDon);
            Controls.Add(lbTongTien);
            Controls.Add(lbSoLuongHoaDon);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Controls.Add(dataGridViewThongKeHoaDon);
            Controls.Add(groupBox2);
            Name = "UsThongKeHoaDon";
            Size = new Size(1624, 935);
            Load += UsThongKeHoaDon_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewThongKeHoaDon).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewThongKeHoaDon;
        private GroupBox groupBox2;
        private TextBox txtGiaTu;
        private GroupBox groupBox1;
        private Label label3;
        private Label label4;
        private DateTimePicker dtpDen;
        private DateTimePicker dtpTu;
        private Label label2;
        private Label label1;
        private TextBox txtGiaDen;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private TextBox txtTimKiem;
        private ComboBox cbTimKiem;
        private Button btnXemChiTiet;
        private Label label5;
        private Label lbSoLuongHoaDon;
        private Label lbTongTien;
        private Label lbSoDon;
        private Label lbTien;
    }
}
