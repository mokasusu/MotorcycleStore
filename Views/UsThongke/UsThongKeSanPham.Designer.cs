namespace Quan_ly_ban_xe_may_2025.Views.UsThongke
{
    partial class UsThongKeSanPham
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
            groupBox1 = new GroupBox();
            txtTimKiem = new TextBox();
            groupBox2 = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            dtpDenNgay = new DateTimePicker();
            dtpTuNgay = new DateTimePicker();
            dataGridViewThongKeSanPham = new DataGridView();
            label3 = new Label();
            label4 = new Label();
            lbban = new Label();
            lbnhap = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewThongKeSanPham).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(txtTimKiem);
            groupBox1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(3, 2);
            groupBox1.Margin = new Padding(2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2);
            groupBox1.Size = new Size(648, 96);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tìm kiếm";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // txtTimKiem
            // 
            txtTimKiem.BackColor = SystemColors.Window;
            txtTimKiem.Font = new Font("Microsoft Sans Serif", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTimKiem.Location = new Point(70, 36);
            txtTimKiem.Margin = new Padding(2);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(386, 34);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox2.BackColor = Color.White;
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(dtpDenNgay);
            groupBox2.Controls.Add(dtpTuNgay);
            groupBox2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(655, 2);
            groupBox2.Margin = new Padding(2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(2);
            groupBox2.Size = new Size(966, 96);
            groupBox2.TabIndex = 15;
            groupBox2.TabStop = false;
            groupBox2.Text = "Lọc theo ngày";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(376, 42);
            label2.Name = "label2";
            label2.Size = new Size(35, 18);
            label2.TabIndex = 3;
            label2.Text = "Đến";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(24, 42);
            label1.Name = "label1";
            label1.Size = new Size(25, 18);
            label1.TabIndex = 2;
            label1.Text = "Từ";
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(548, 42);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(198, 24);
            dtpDenNgay.TabIndex = 1;
            dtpDenNgay.ValueChanged += dtpDenNgay_ValueChanged;
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(87, 42);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(200, 24);
            dtpTuNgay.TabIndex = 0;
            dtpTuNgay.ValueChanged += dtpTuNgay_ValueChanged;
            // 
            // dataGridViewThongKeSanPham
            // 
            dataGridViewThongKeSanPham.AllowUserToDeleteRows = false;
            dataGridViewThongKeSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewThongKeSanPham.BackgroundColor = SystemColors.Control;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewThongKeSanPham.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewThongKeSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewThongKeSanPham.Location = new Point(3, 103);
            dataGridViewThongKeSanPham.Name = "dataGridViewThongKeSanPham";
            dataGridViewThongKeSanPham.ReadOnly = true;
            dataGridViewThongKeSanPham.RowHeadersWidth = 51;
            dataGridViewThongKeSanPham.Size = new Size(1618, 468);
            dataGridViewThongKeSanPham.TabIndex = 16;
            dataGridViewThongKeSanPham.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(156, 607);
            label3.Name = "label3";
            label3.Size = new Size(193, 25);
            label3.TabIndex = 17;
            label3.Text = "Tổng số lượng nhập: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(968, 607);
            label4.Name = "label4";
            label4.Size = new Size(182, 25);
            label4.TabIndex = 18;
            label4.Text = "Tổng số lượng bán: ";
            // 
            // lbban
            // 
            lbban.AutoSize = true;
            lbban.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbban.Location = new Point(1156, 607);
            lbban.Name = "lbban";
            lbban.Size = new Size(44, 25);
            lbban.TabIndex = 19;
            lbban.Text = "ban";
            // 
            // lbnhap
            // 
            lbnhap.AutoSize = true;
            lbnhap.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbnhap.Location = new Point(344, 607);
            lbnhap.Name = "lbnhap";
            lbnhap.Size = new Size(55, 25);
            lbnhap.TabIndex = 20;
            lbnhap.Text = "nhap";
            // 
            // UsThongKeSanPham
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lbnhap);
            Controls.Add(lbban);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(dataGridViewThongKeSanPham);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "UsThongKeSanPham";
            Size = new Size(1624, 935);
            Load += UsThongKeSanPham_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewThongKeSanPham).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtTimKiem;
        private GroupBox groupBox2;
        private Label label2;
        private Label label1;
        private DateTimePicker dtpDenNgay;
        private DateTimePicker dtpTuNgay;
        private DataGridView dataGridViewThongKeSanPham;
        private Label label3;
        private Label label4;
        private Label lbban;
        private Label lbnhap;
    }
}
