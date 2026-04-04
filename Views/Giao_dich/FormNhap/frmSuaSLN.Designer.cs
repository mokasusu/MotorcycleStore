namespace Quan_ly_ban_xe_may_2025.Views.FormNhap
{
    partial class frmSuaSLN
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
            label2 = new Label();
            btnHuy = new Button();
            btnOK = new Button();
            txtSoLuong = new TextBox();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20F);
            label2.Location = new Point(46, 13);
            label2.Name = "label2";
            label2.Size = new Size(162, 46);
            label2.TabIndex = 12;
            label2.Text = "Số Lượng";
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(131, 118);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 11;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(31, 118);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(94, 29);
            btnOK.TabIndex = 10;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Font = new Font("Segoe UI", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSoLuong.Location = new Point(11, 61);
            txtSoLuong.Margin = new Padding(2);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(236, 39);
            txtSoLuong.TabIndex = 9;
            txtSoLuong.TextAlign = HorizontalAlignment.Center;
            // 
            // frmSuaSLN
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(258, 160);
            Controls.Add(label2);
            Controls.Add(btnHuy);
            Controls.Add(btnOK);
            Controls.Add(txtSoLuong);
            Name = "frmSuaSLN";
            Text = "frmSuaSLN";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Button btnHuy;
        private Button btnOK;
        private TextBox txtSoLuong;
    }
}