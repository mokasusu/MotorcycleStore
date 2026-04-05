namespace Quan_ly_ban_xe_may_2025.Views
{
    partial class UsThongTin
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtHoTen = new TextBox();
            cbGioiTinh = new ComboBox();
            txtEmail = new TextBox();
            mskSDT = new MaskedTextBox();
            btnThayDoi = new Button();
            linkLabelDMK = new LinkLabel();
            dtpNgaySinh = new DateTimePicker();
            txtQueQuan = new TextBox();
            label6 = new Label();
            btnLuu = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(57, 44);
            label1.Name = "label1";
            label1.Size = new Size(73, 20);
            label1.TabIndex = 0;
            label1.Text = "Họ và tên";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(57, 90);
            label2.Name = "label2";
            label2.Size = new Size(74, 20);
            label2.TabIndex = 1;
            label2.Text = "Ngày sinh";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(57, 135);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 2;
            label3.Text = "Giới tính";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(57, 290);
            label4.Name = "label4";
            label4.Size = new Size(97, 20);
            label4.TabIndex = 3;
            label4.Text = "Số điện thoại";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(57, 239);
            label5.Name = "label5";
            label5.Size = new Size(46, 20);
            label5.TabIndex = 4;
            label5.Text = "Email";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(185, 41);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(200, 27);
            txtHoTen.TabIndex = 5;
            // 
            // cbGioiTinh
            // 
            cbGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cbGioiTinh.FormattingEnabled = true;
            cbGioiTinh.Location = new Point(185, 132);
            cbGioiTinh.Name = "cbGioiTinh";
            cbGioiTinh.Size = new Size(200, 28);
            cbGioiTinh.TabIndex = 7;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(185, 236);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 27);
            txtEmail.TabIndex = 8;
            // 
            // mskSDT
            // 
            mskSDT.Location = new Point(185, 287);
            mskSDT.Mask = "(999) 000-0000";
            mskSDT.Name = "mskSDT";
            mskSDT.Size = new Size(200, 27);
            mskSDT.TabIndex = 9;
            // 
            // btnThayDoi
            // 
            btnThayDoi.Location = new Point(185, 332);
            btnThayDoi.Name = "btnThayDoi";
            btnThayDoi.Size = new Size(98, 29);
            btnThayDoi.TabIndex = 10;
            btnThayDoi.Text = "Thay đổi";
            btnThayDoi.UseVisualStyleBackColor = true;
            btnThayDoi.Click += btnThayDoi_Click;
            // 
            // linkLabelDMK
            // 
            linkLabelDMK.AutoSize = true;
            linkLabelDMK.Location = new Point(185, 364);
            linkLabelDMK.Name = "linkLabelDMK";
            linkLabelDMK.Size = new Size(98, 20);
            linkLabelDMK.TabIndex = 11;
            linkLabelDMK.TabStop = true;
            linkLabelDMK.Text = "Đổi mật khẩu";
            linkLabelDMK.LinkClicked += linkLabelDMK_LinkClicked;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Location = new Point(185, 85);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(200, 27);
            dtpNgaySinh.TabIndex = 12;
            // 
            // txtQueQuan
            // 
            txtQueQuan.Location = new Point(185, 183);
            txtQueQuan.Name = "txtQueQuan";
            txtQueQuan.Size = new Size(200, 27);
            txtQueQuan.TabIndex = 14;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(57, 186);
            label6.Name = "label6";
            label6.Size = new Size(73, 20);
            label6.TabIndex = 13;
            label6.Text = "Quê quán";
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(133, 332);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 15;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(233, 332);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 16;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // UsThongTin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(txtQueQuan);
            Controls.Add(label6);
            Controls.Add(dtpNgaySinh);
            Controls.Add(linkLabelDMK);
            Controls.Add(btnThayDoi);
            Controls.Add(mskSDT);
            Controls.Add(txtEmail);
            Controls.Add(cbGioiTinh);
            Controls.Add(txtHoTen);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "UsThongTin";
            Size = new Size(1624, 935);
            Load += UsThongTin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtHoTen;
        private ComboBox cbGioiTinh;
        private TextBox txtEmail;
        private MaskedTextBox mskSDT;
        private Button btnThayDoi;
        private LinkLabel linkLabelDMK;
        private DateTimePicker dtpNgaySinh;
        private TextBox txtQueQuan;
        private Label label6;
        private Button btnLuu;
        private Button btnHuy;
    }
}
