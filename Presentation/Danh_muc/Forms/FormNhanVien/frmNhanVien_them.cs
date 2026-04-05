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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Quan_ly_ban_xe_may_2025.FormNhanVien
{
    public partial class frmNhanVien_them : Form
    {
        public frmNhanVien_them()
        {
            InitializeComponent();
        }
        private readonly NhanVienService _nhanVienService = new NhanVienService();
        private readonly CongViecService _congViecService = new CongViecService();


        public void resetTextBox()
        {
            txtTenNV.Text = "";
            txtDiaChi.Text = "";
            txtDienThoai.Text = "";
            cbGioiTinh.SelectedIndex = 0;
            cbMaCV.SelectedIndex = 0;

        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            var nv = new NhanVien(
                txtMaNV.Text.Trim(),
                txtTenNV.Text.Trim(),
                cbGioiTinh.Text,
                txtDiaChi.Text.Trim(),
                txtDienThoai.Text.Trim(),
                dateTimePicker.Value,
                cbMaCV.SelectedValue?.ToString() ?? string.Empty,
                decimal.TryParse(txtLuong.Text, out var luong) ? luong : 0
            );
            if (!_nhanVienService.Validate(nv, out string error))
            {
                MessageBox.Show(error, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (error.Contains("Tên")) txtTenNV.Focus();
                else if (error.Contains("địa chỉ")) txtDiaChi.Focus();
                else if (error.Contains("điện thoại")) txtDienThoai.Focus();
                else if (error.Contains("lương")) txtLuong.Focus();
                else if (error.Contains("ngày sinh")) dateTimePicker.Focus();
                return;
            }
            try
            {
                int result = _nhanVienService.Insert(nv);
                if (result > 0)
                {
                    MessageBox.Show("Thêm nhân viên thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Thêm nhân viên thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            khoiTaoIDNV();
            resetTextBox();
            txtMaNV.Focus();
        }

        public void khoiTaoIDNV()
        {
            // Sinh mã NV tự động dựa trên danh sách hiện có
            var all = _nhanVienService.GetAll();
            int max = 0;
            foreach (var nv in all)
            {
                if (nv.MaNV != null && nv.MaNV.StartsWith("NV"))
                {
                    if (int.TryParse(nv.MaNV.Substring(2), out int num))
                    {
                        if (num > max) max = num;
                    }
                }
            }
            txtMaNV.Text = "NV" + (max + 1);
        }

        private void frmNhanVien_them_Load(object sender, EventArgs e)
        {
            khoiTaoIDNV();
            cbGioiTinh.SelectedIndex = 0;
            // Load danh sách công việc vào ComboBox bằng Service chuẩn 3 lớp
            var dsCongViec = _congViecService.GetAll();
            cbMaCV.DataSource = dsCongViec;
            cbMaCV.DisplayMember = "MaCV";
            cbMaCV.ValueMember = "MaCV";
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cbMaCV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbMaCV.SelectedItem is CongViec cv && cv != null)
            {
                txtTenCV.Text = cv.TenCV;
                txtLuong.Text = cv.LuongThang.ToString();
            }
        }

        private void txtDienThoai_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDienThoai_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                // Ngăn không cho ký tự đó được nhập
                e.Handled = true;
            }
        }
    }
}
