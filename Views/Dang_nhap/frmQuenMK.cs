using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.Views.Dang_nhap;

namespace Quan_ly_ban_xe_may_2025.Views.FormDangNhap
{
    public partial class frmQuenMK : Form
    {
        public frmQuenMK()
        {
            InitializeComponent();
            lblMatkhau.Text = "Mật khẩu của bạn là: ";
        }
        Modify modify = new Modify();
        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text;
            if (email.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập email", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtEmail.Focus();
                return;
            }
            else
            {
                string query = "SELECT * FROM tblTaiKhoan WHERE Email = '" + email + "'";
                if (modify.Taikhoans(query).Count != 0)
                {
                    lblMatkhau.ForeColor = Color.Blue;
                    lblMatkhau.Text = "Mật khẩu của bạn là: " + modify.Taikhoans(query)[0].MatKhau;
                }
                else
                {
                    lblMatkhau.ForeColor = Color.Red;
                    MessageBox.Show("Email không chính xác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
