using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.Application.Services;
using Quan_ly_ban_xe_may_2025.Domain.Entities;

namespace Quan_ly_ban_xe_may_2025.Views.FormDangNhap
{
    public partial class frmSignUp : Form
    {
        public frmSignUp()
        {
            InitializeComponent();
        }

        public bool checkAccount(string ac)
        {
            return Regex.IsMatch(ac, "^[a-zA-Z0-9]{6,24}$");
        }
        public bool checkPassword(string pass)
        {
            return Regex.IsMatch(pass, "^[a-zA-Z0-9]{6,24}$");
        }
        public bool checkEmail(string email)
        {
            return Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
        }
        private readonly TaiKhoanService _taiKhoanService = new TaiKhoanService();
        private void btnDangky_Click(object sender, EventArgs e)
        {
            string tentk = txtTaikhoan.Text.Trim();
            string matkhau = txtMatkhau.Text.Trim();
            string xnmatkhau = txtXacnhan.Text.Trim();
            string email = txtEmail.Text.Trim();

            // Validate input
            if (tentk == "") { ShowError(txtTaikhoan, "Vui lòng nhập tên tài khoản"); return; }
            if (matkhau == "") { ShowError(txtMatkhau, "Vui lòng nhập mật khẩu"); return; }
            if (xnmatkhau == "") { ShowError(txtXacnhan, "Vui lòng xác nhận mật khẩu"); return; }
            if (email == "") { ShowError(txtEmail, "Vui lòng nhập email"); return; }
            if (!checkAccount(tentk)) { ShowError(txtTaikhoan, "Tên tài khoản không hợp lệ!"); return; }
            if (!checkPassword(matkhau)) { ShowError(txtMatkhau, "Mật khẩu không hợp lệ!"); return; }
            if (!checkEmail(email)) { ShowError(txtEmail, "Email không hợp lệ!"); return; }
            if (matkhau != xnmatkhau) { ShowError(txtXacnhan, "Mật khẩu xác nhận không khớp!"); return; }

            // Kiểm tra trùng tài khoản
            if (_taiKhoanService.FindByUsername(tentk) != null)
            {
                ShowError(txtTaikhoan, "Tài khoản đã tồn tại!");
                return;
            }
            // Kiểm tra trùng email
            if (_taiKhoanService.GetAll().Any(tk => tk.Email == email))
            {
                ShowError(txtEmail, "Email đã tồn tại!");
                return;
            }

            // Đăng ký tài khoản
            try
            {
                var tk = new TaiKhoan
                {
                    TenTaiKhoan = tentk,
                    MatKhau = matkhau,
                    Email = email
                };
                _taiKhoanService.Insert(tk);
                if (MessageBox.Show("Đăng ký thành công! Bạn có muốn đăng nhập?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    this.Hide();
                    Form frmLogin = new frmLogin();
                    frmLogin.Show();
                }
            }
            catch
            {
                MessageBox.Show("Tài khoản này đã được đăng ký!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowError(Control control, string message)
        {
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
        }
    }
}
