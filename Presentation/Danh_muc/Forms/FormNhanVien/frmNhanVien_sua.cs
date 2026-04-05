using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Application.Services;

namespace Quan_ly_ban_xe_may_2025.FormNhanVien
{
    public partial class frmNhanVien_sua : Form
    {
        public frmNhanVien_sua(NhanVien nv, String tenCV)
        {
            InitializeComponent();
            txtMaNV.Text = nv.MaNV;
            txtTenNV.Text = nv.TenNV;
            txtDiaChi.Text = nv.DiaChi;
            txtDienThoai.Text = nv.SDT;
            cbGioiTinh.Text = nv.GioiTinh;
            dateTimePicker.Text = nv.NgaySinh.ToString();
            txtLuong.Text = nv.LuongThang.ToString();
            txtTenCV.Text = tenCV;
            // Load danh sách công việc vào ComboBox bằng Service chuẩn 3 lớp
            var congViecService = new CongViecService();
            var dsCongViec = congViecService.GetAll();
            cbMaCV.DataSource = dsCongViec;
            cbMaCV.DisplayMember = "MaCV";
            cbMaCV.ValueMember = "MaCV";
            // Set selected index based on MaCV
            var found = dsCongViec.FindIndex(cv => cv.MaCV == nv.MaCV);
            cbMaCV.SelectedIndex = found >= 0 ? found : 0;

        }
        private readonly NhanVienService _nhanVienService = new NhanVienService();


        private void btnLuu_Click(object sender, EventArgs e)
        {
            var nv = new NhanVien(
                txtMaNV.Text.Trim(),
                txtTenNV.Text.Trim(),
                cbGioiTinh.Text,
                txtDiaChi.Text.Trim(),
                txtDienThoai.Text.Trim(),
                dateTimePicker.Value,
                cbMaCV.Text,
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
                int result = _nhanVienService.Update(nv);
                if (result > 0)
                {
                    MessageBox.Show("Sửa thông tin nhân viên thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Sửa thông tin nhân viên thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void frmNhanVien_sua_Load(object sender, EventArgs e)
        {
            txtMaNV.Enabled = false;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
