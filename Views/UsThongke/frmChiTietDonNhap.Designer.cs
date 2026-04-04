namespace Quan_ly_ban_xe_may_2025.Views.UsThongke
{
    partial class frmChiTietDonNhap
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            dataGridView1 = new DataGridView();
            label5 = new Label();
            label6 = new Label();
            lbMaDon = new Label();
            lbNgayNhap = new Label();
            lbMaNV = new Label();
            lbTenNV = new Label();
            lbTongTien = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 0, 0);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(948, 87);
            panel1.TabIndex = 73;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 27.8571434F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(247, 9);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(414, 55);
            label1.TabIndex = 0;
            label1.Text = "Chi tiết đơn nhập";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(38, 113);
            label2.Name = "label2";
            label2.Size = new Size(78, 25);
            label2.TabIndex = 74;
            label2.Text = "Mã đơn:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F);
            label3.Location = new Point(38, 172);
            label3.Name = "label3";
            label3.Size = new Size(108, 25);
            label3.TabIndex = 75;
            label3.Text = "Ngày nhập: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F);
            label4.Location = new Point(529, 172);
            label4.Name = "label4";
            label4.Size = new Size(123, 25);
            label4.TabIndex = 76;
            label4.Text = "Tên nhân viên:";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(38, 211);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(879, 182);
            dataGridView1.TabIndex = 77;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(32, 423);
            label5.Name = "label5";
            label5.Size = new Size(114, 28);
            label5.TabIndex = 78;
            label5.Text = "Tổng tiền: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F);
            label6.Location = new Point(529, 113);
            label6.Name = "label6";
            label6.Size = new Size(122, 25);
            label6.TabIndex = 79;
            label6.Text = "Mã nhân viên:";
            // 
            // lbMaDon
            // 
            lbMaDon.AutoSize = true;
            lbMaDon.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbMaDon.Location = new Point(122, 113);
            lbMaDon.Name = "lbMaDon";
            lbMaDon.Size = new Size(44, 25);
            lbMaDon.TabIndex = 80;
            lbMaDon.Text = "đơn";
            // 
            // lbNgayNhap
            // 
            lbNgayNhap.AutoSize = true;
            lbNgayNhap.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbNgayNhap.Location = new Point(152, 172);
            lbNgayNhap.Name = "lbNgayNhap";
            lbNgayNhap.Size = new Size(51, 25);
            lbNgayNhap.TabIndex = 81;
            lbNgayNhap.Text = "ngày";
            // 
            // lbMaNV
            // 
            lbMaNV.AutoSize = true;
            lbMaNV.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbMaNV.Location = new Point(657, 113);
            lbMaNV.Name = "lbMaNV";
            lbMaNV.Size = new Size(37, 25);
            lbMaNV.TabIndex = 82;
            lbMaNV.Text = "mã";
            // 
            // lbTenNV
            // 
            lbTenNV.AutoSize = true;
            lbTenNV.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbTenNV.Location = new Point(658, 172);
            lbTenNV.Name = "lbTenNV";
            lbTenNV.Size = new Size(37, 25);
            lbTenNV.TabIndex = 83;
            lbTenNV.Text = "tên";
            // 
            // lbTongTien
            // 
            lbTongTien.AutoSize = true;
            lbTongTien.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbTongTien.Location = new Point(152, 423);
            lbTongTien.Name = "lbTongTien";
            lbTongTien.Size = new Size(114, 28);
            lbTongTien.TabIndex = 84;
            lbTongTien.Text = "Tổng tiền: ";
            // 
            // frmChiTietDonNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(948, 492);
            Controls.Add(lbTongTien);
            Controls.Add(lbTenNV);
            Controls.Add(lbMaNV);
            Controls.Add(lbNgayNhap);
            Controls.Add(lbMaDon);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(dataGridView1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "frmChiTietDonNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmChiTietDonNhap";
            Load += frmChiTietDonNhap_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private DataGridView dataGridView1;
        private Label label5;
        private Label label6;
        private Label lbMaDon;
        private Label lbNgayNhap;
        private Label lbMaNV;
        private Label lbTenNV;
        private Label lbTongTien;
    }
}