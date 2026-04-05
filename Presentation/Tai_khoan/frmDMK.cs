using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quan_ly_ban_xe_may_2025.Views
{
    public partial class frmDMK : Form
    {
        public frmDMK()
        {
            InitializeComponent();
        }

        private readonly Application.Services.TaiKhoanService _taiKhoanService = new Application.Services.TaiKhoanService();
        public string CurrentUsername { get; set; } = string.Empty;

        private void frmDMK_Load(object sender, EventArgs e)
        {
            label5.Visible = false;
            label6.Visible = false;
            label7.Visible = false;
        }

        private void btnDMK_Click(object sender, EventArgs e)
        {
            CheckMK();
            if (label5.Visible)
            {
                txtMKCu.Focus();
                return;
            }
            if (label6.Visible)
            {
                txtMKCu.Focus();
                return;
            }
            if (label7.Visible)
            {
                txtMKMoi2.Focus();
                return;
            }
            string mkmoi = txtMKMoi1.Text.Trim();
            var tk = _taiKhoanService.FindByUsername(CurrentUsername);
            if (tk == null)
            {
                MessageBox.Show("Không tìm thấy tài khoản hiện tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            tk.MatKhau = mkmoi;
            _taiKhoanService.Update(tk);
            MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void CheckMK()
        {
            var tk = _taiKhoanService.FindByUsername(CurrentUsername);
            string mkcu = tk?.MatKhau ?? string.Empty;
            string mkcu_nhap = txtMKCu.Text.Trim();
            string mkmoi1 = txtMKMoi1.Text.Trim();
            string mkmoi2 = txtMKMoi2.Text.Trim();
            if (mkcu != mkcu_nhap)
            {
                label5.Visible = true;
                label5.Text = "mật khẩu không đúng";
            }
            else
            {
                label5.Visible = false;
            }
            if (string.IsNullOrWhiteSpace(mkmoi1))
            {
                label6.Visible = true;
                label6.Text = "Vui lòng nhập mật khẩu mới!";
            }
            else
            {
                label6.Visible = false;
            }
            if (mkmoi1 != mkmoi2)
            {
                label7.Visible = true;
                label7.Text = "mật khẩu không khớp!";
            }
            else
            {
                label7.Visible = false;
            }
        }
    }
}
