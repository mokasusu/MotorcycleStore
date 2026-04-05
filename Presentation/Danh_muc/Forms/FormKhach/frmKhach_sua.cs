using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025.FormKhach
{
    public partial class frmKhach_sua : Form
    {
        public frmKhach_sua(String ma, String ten, String diaChi, String sdt)
        {
            InitializeComponent();
            txtMa.Text = ma;
            txtTen.Text = ten;
            txtDiaChi.Text = diaChi;
            txtSDT.Text = sdt;
        }
        private readonly Application.Services.KhachHangService _khachHangService = new Application.Services.KhachHangService();

        private void btnLuu_Click(object sender, EventArgs e)
        {
            var kh = new Quan_ly_ban_xe_may_2025.Domain.Entities.KhachHang
            {
                MaKH = txtMa.Text.Trim(),
                Ten = txtTen.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                SDT = txtSDT.Text.Trim()
            };
            if (!_khachHangService.Validate(kh, out string error))
            {
                MessageBox.Show(error, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (error.Contains("Tên")) txtTen.Focus();
                else if (error.Contains("địa chỉ")) txtDiaChi.Focus();
                else if (error.Contains("điện thoại")) txtSDT.Focus();
                return;
            }
            try
            {
                int result = _khachHangService.Update(kh);
                if (result > 0)
                {
                    MessageBox.Show("Sửa thông tin khách hàng thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Sửa thông tin khách hàng thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Close();
        }

        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
