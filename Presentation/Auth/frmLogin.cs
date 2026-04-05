// using Quan_ly_ban_xe_may_2025.Views.Dang_nhap;
using Quan_ly_ban_xe_may_2025.Views.FormDangNhap;

namespace Quan_ly_ban_xe_may_2025
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            txtTaikhoan.Text = "adminne";
            txtMatkhau.Text = "123456";
        }
        // Sử dụng Service chuẩn 3 lớp
        private readonly Application.Services.TaiKhoanService _taiKhoanService = new Application.Services.TaiKhoanService();
        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            string tenTK = txtTaikhoan.Text.Trim();
            string matKhau = txtMatkhau.Text.Trim();

            if (tenTK == "") { ShowError(txtTaikhoan, "Vui lòng nhập tên tài khoản"); return; }
            if (matKhau == "") { ShowError(txtMatkhau, "Vui lòng nhập mật khẩu"); return; }

            var tk = _taiKhoanService.FindByUsername(tenTK);
            if (tk != null && tk.MatKhau == matKhau)
            {
                this.Hide();
                Form fMain = new frmMain();
                fMain.ShowDialog();
            }
            else
            {
                ShowError(txtTaikhoan, "Tên tài khoản hoặc mật khẩu không chính xác!");
            }
        }

        private void ShowError(Control control, string message)
        {
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
        }

        private void frmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            System.Windows.Forms.Application.Exit();
        }

        private void linklbDangky_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmSignUp frmSignUp = new frmSignUp();
            frmSignUp.ShowDialog();
        }

        private void linklbQuenMK_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmQuenMK frmQuenMK = new frmQuenMK();
            frmQuenMK.ShowDialog();
        }
    }
}
