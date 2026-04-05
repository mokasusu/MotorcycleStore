using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quan_ly_ban_xe_may_2025.Views.FormDangNhap
{
    public partial class frmQuenMK : Form
    {
        public frmQuenMK()
        {
            InitializeComponent();
            lblMatkhau.Text = "Mật khẩu của bạn là: ";
        }
        private readonly Application.Services.TaiKhoanService _taiKhoanService = new Application.Services.TaiKhoanService();
        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Vui lòng nhập email", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtEmail.Focus();
                return;
            }
            if (!IsValidEmail(email))
            {
                MessageBox.Show("Email không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }
            var tk = _taiKhoanService.GetAll().FirstOrDefault(x => x.Email == email);
            if (tk != null)
            {
                lblMatkhau.ForeColor = Color.Blue;
                lblMatkhau.Text = $"Mật khẩu của bạn là: {tk.MatKhau}";
            }
            else
            {
                lblMatkhau.ForeColor = Color.Red;
                MessageBox.Show("Email không chính xác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
