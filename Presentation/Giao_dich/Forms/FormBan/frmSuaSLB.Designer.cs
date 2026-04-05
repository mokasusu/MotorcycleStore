namespace Quan_ly_ban_xe_may_2025.Views.FormBan
{
    partial class frmSuaSLB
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
            txtSoLuong = new TextBox();
            label1 = new Label();
            btnOK = new Button();
            btnHuy = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtSoLuong
            // 
            txtSoLuong.Font = new Font("Segoe UI", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSoLuong.Location = new Point(11, 57);
            txtSoLuong.Margin = new Padding(2);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(236, 39);
            txtSoLuong.TabIndex = 5;
            txtSoLuong.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(11, 9);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(0, 32);
            label1.TabIndex = 4;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(31, 114);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(94, 29);
            btnOK.TabIndex = 6;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += button1_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(131, 114);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 7;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20F);
            label2.Location = new Point(46, 9);
            label2.Name = "label2";
            label2.Size = new Size(162, 46);
            label2.TabIndex = 8;
            label2.Text = "Số Lượng";
            // 
            // frmSuaSLB
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(258, 160);
            Controls.Add(label2);
            Controls.Add(btnHuy);
            Controls.Add(btnOK);
            Controls.Add(txtSoLuong);
            Controls.Add(label1);
            Margin = new Padding(2);
            Name = "frmSuaSLB";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thay đổi số lượng bán";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtSoLuong;
        private Label label1;
        private Button btnOK;
        private Button btnHuy;
        private Label label2;
    }
}