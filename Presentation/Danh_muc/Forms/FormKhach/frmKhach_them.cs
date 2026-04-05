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
using Quan_ly_ban_xe_may_2025.Application.Services;
using Quan_ly_ban_xe_may_2025.Domain.Entities;

namespace Quan_ly_ban_xe_may_2025.FormKhach
{
    public partial class frmKhach_them : Form
    {
        public frmKhach_them()
        {
            InitializeComponent();
        }
        private readonly KhachHangService _khachHangService = new KhachHangService();

        public void khoiTaoIDKH()
        {
            // Sinh mã KH tự động dựa trên danh sách hiện có
            var all = _khachHangService.GetAll();
            int max = 0;
            foreach (var kh in all)
            {
                if (kh.MaKH != null && kh.MaKH.StartsWith("KH"))
                {
                    if (int.TryParse(kh.MaKH.Substring(2), out int num))
                    {
                        if (num > max) max = num;
                    }
                }
            }
            txtMa.Text = "KH" + (max + 1);
        }
        private void frmKhach_them_Load(object sender, EventArgs e)
        {
            khoiTaoIDKH();
        }
        public void resetTextBox()
        {
            txtTen.Text = "";
            txtDiaChi.Text = "";
            txtSDT.Text = "";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            var kh = new KhachHang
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
                int result = _khachHangService.Insert(kh);
                if (result > 0)
                {
                    MessageBox.Show("Thêm khách hàng thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Thêm khách hàng thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            khoiTaoIDKH();
            resetTextBox();
            txtTen.Focus();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
