using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Functions;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025.Views.FormDMHang
{
    public partial class frmHang_Sua : Form
    {
        String maLoai, maMau, maNuocSX, maPhanh, maHangSX, maNCC;
        public frmHang_Sua(DMHang hang)
        {
            InitializeComponent();
            txtMaHang.Text = hang.MaHang;
            txtTenHang.Text = hang.TenHang;
            txtNamSX.Text = hang.NamSX.ToString();
            txtDungTichXang.Text = hang.DungTichBinhXang.ToString();
            txtSoLuong.Text = hang.SoLuong.ToString();
            txtDonGiaBan.Text = hang.DonGiaBan.ToString();
            txtDonGiaNhap.Text = hang.DonGiaNhap.ToString();
            txtThoiGianBaoHanh.Text = hang.ThoiGianBaoHanh.ToString();
            txtPhanKhoi.Text = hang.PhanKhoi.ToString();
            maLoai = hang.MaLoai;
            maMau = hang.MaMau;
            maNuocSX = hang.MaNuocSX;
            maPhanh = hang.MaPhanh;
            maHangSX = hang.MaHangSX;
            maNCC = hang.MaNcc;
        }
        private readonly Application.Services.HangService _hangService = new Application.Services.HangService();
        private string selectedImagePath = null;
        private void frmHang_Sua_Load(object sender, EventArgs e)
        {
            cbMaLoai.DataSource = _hangService.GetLookup("tblTheLoai");
            cbMaLoai.ValueMember = "MaLoai";
            cbMaLoai.DisplayMember = "MaLoai";
            cbMaLoai.Text = maLoai;

            cbMaMau.DataSource = _hangService.GetLookup("tblMauSac");
            cbMaMau.ValueMember = "MaMau";
            cbMaMau.DisplayMember = "MaMau";
            cbMaMau.Text = maMau;

            cbMaNuocSX.DataSource = _hangService.GetLookup("tblNuocSX");
            cbMaNuocSX.ValueMember = "MaNuocSX";
            cbMaNuocSX.DisplayMember = "MaNuocSX";
            cbMaNuocSX.Text = maNuocSX;

            cbMaPhanh.DataSource = _hangService.GetLookup("tblPhanhXe");
            cbMaPhanh.ValueMember = "MaPhanh";
            cbMaPhanh.DisplayMember = "MaPhanh";
            cbMaPhanh.Text = maPhanh;

            cbMaHangSX.DataSource = _hangService.GetLookup("tblHangSX");
            cbMaHangSX.ValueMember = "MaHangSX";
            cbMaHangSX.DisplayMember = "MaHangSX";
            cbMaHangSX.Text = maHangSX;

            cbMaNCC.DataSource = _hangService.GetLookup("tblNhaCungCap");
            cbMaNCC.ValueMember = "MaNCC";
            cbMaNCC.DisplayMember = "MaNCC";
            cbMaNCC.Text = maNCC;

            // TODO: Implement image loading if needed
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }



        private void cbMaLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView drv = cbMaLoai.SelectedItem as DataRowView;
            if (drv != null)
            {
                txtTenLoai.Text = drv["TenLoai"].ToString();
            }
            else
            {
                txtTenLoai.Text = string.Empty;
            }
        }

        private void cbMaMau_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView drv = cbMaMau.SelectedItem as DataRowView;
            if (drv != null)
            {
                txtTenMau.Text = drv["TenMau"].ToString();
            }
            else
            {
                txtTenMau.Text = string.Empty;
            }
        }

        private void cbMaPhanh_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView drv = cbMaPhanh.SelectedItem as DataRowView;
            if (drv != null)
            {
                txtTenPhanh.Text = drv["TenPhanh"].ToString();
            }
            else
            {
                txtTenPhanh.Text = string.Empty;
            }
        }

        private void cbMaNuocSX_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView drv = cbMaNuocSX.SelectedItem as DataRowView;
            if (drv != null)
            {
                txtTenNuocSX.Text = drv["TenNuocSX"].ToString();
            }
            else
            {
                txtTenNuocSX.Text = string.Empty;
            }
        }

        private void cbMaHangSX_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView drv = cbMaHangSX.SelectedItem as DataRowView;
            if (drv != null)
            {
                txtHangSX.Text = drv["TenHangSX"].ToString();
            }
            else
            {
                txtHangSX.Text = string.Empty;
            }
        }

        private void txtNamSX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDungTichXang_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPhanKhoi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDonGiaNhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDonGiaBan_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtThoiGianBaoHanh_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Gather data from UI
            var hang = new Domain.Entities.Hang(
                txtMaHang.Text,
                txtTenHang.Text,
                cbMaLoai.Text,
                cbMaHangSX.Text,
                cbMaMau.Text,
                int.TryParse(txtNamSX.Text, out var namSX) ? namSX : 0,
                cbMaPhanh.Text,
                int.TryParse(txtPhanKhoi.Text, out var phanKhoi) ? phanKhoi : 0,
                decimal.TryParse(txtDungTichXang.Text, out var dungTich) ? dungTich : 0,
                cbMaNuocSX.Text,
                int.TryParse(txtSoLuong.Text, out var soLuong) ? soLuong : 0,
                decimal.TryParse(txtDonGiaNhap.Text, out var donGiaNhap) ? donGiaNhap : 0,
                decimal.TryParse(txtDonGiaBan.Text, out var donGiaBan) ? donGiaBan : 0,
                int.TryParse(txtThoiGianBaoHanh.Text, out var baoHanh) ? baoHanh : 0,
                cbMaNCC.Text
            );

            // Validate
            if (!_hangService.Validate(hang, out string error))
            {
                MessageBox.Show(error, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Update
            int rowEffect = _hangService.Update(hang);
            if (rowEffect != 0)
            {
                MessageBox.Show("Sửa hàng thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Sửa hàng thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtDonGiaNhap_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtDonGiaNhap.Text, out var donGiaNhap))
            {
                txtDonGiaBan.Text = _hangService.CalcDonGiaBan(donGiaNhap).ToString();
            }
        }

        private void cbMaNCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView drv = cbMaNCC.SelectedItem as DataRowView;
            if (drv != null)
            {
                txtNhaCungCap.Text = drv["TenNCC"].ToString();
            }
            else
            {
                txtNhaCungCap.Text = string.Empty;
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            selectedImagePath = SqlFunctions.ChonAnh(pictureBox1);
        }
    }
}
