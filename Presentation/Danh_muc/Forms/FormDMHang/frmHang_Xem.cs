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
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;
using Quan_ly_ban_xe_may_2025.Application.Services;
using Quan_ly_ban_xe_may_2025.Application.DTOs;

namespace Quan_ly_ban_xe_may_2025.Views.FormDMHang
{
    public partial class frmHang_Xem : Form
    {
        public frmHang_Xem(Hang hang)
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
        String maLoai, maMau, maNuocSX, maPhanh, maHangSX, maNCC;
        private void txtNhaCungCap_TextChanged(object sender, EventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }
        private void frmHang_Xem_Load(object sender, EventArgs e)
        {
            // Bind ComboBox bằng Service + Helper, không dùng SQL/DataTable
            ComboBoxHelper.Bind(cbMaLoai, ThongSoService.GetTheLoaiComboBoxItems());
            ComboBoxHelper.Bind(cbMaMau, ThongSoService.GetMauSacComboBoxItems());

            ComboBoxHelper.Bind(cbMaNuocSX, ThongSoService.GetNuocSXComboBoxItems());
            ComboBoxHelper.Bind(cbMaPhanh, ThongSoService.GetPhanhXeComboBoxItems());
            ComboBoxHelper.Bind(cbMaHangSX, ThongSoService.GetHangSXComboBoxItems());
            ComboBoxHelper.Bind(cbMaNCC, new NCCService().GetNCCComboBoxItems());

            cbMaLoai.SelectedValue = maLoai;
            cbMaMau.SelectedValue = maMau;
            cbMaNuocSX.SelectedValue = maNuocSX;
            cbMaHangSX.SelectedValue = maHangSX;
            cbMaPhanh.SelectedValue = maPhanh;
            cbMaNCC.SelectedValue = maNCC;

            string maHang = txtMaHang.Text;
            Application.Helpers.ImageHelper.ShowImageByMaHang(pictureBox1, maHang, "ProductImages");

            // Lấy tên hiển thị từ ComboBoxDTO
            var loai = cbMaLoai.SelectedItem as Quan_ly_ban_xe_may_2025.Application.DTOs.ComboBoxDTO;
            txtTenLoai.Text = loai?.Display;
            var hangsx = cbMaHangSX.SelectedItem as Quan_ly_ban_xe_may_2025.Application.DTOs.ComboBoxDTO;
            txtHangSX.Text = hangsx?.Display;
            var mau = cbMaMau.SelectedItem as Quan_ly_ban_xe_may_2025.Application.DTOs.ComboBoxDTO;
            txtTenMau.Text = mau?.Display;
            var phanh = cbMaPhanh.SelectedItem as Quan_ly_ban_xe_may_2025.Application.DTOs.ComboBoxDTO;
            txtTenPhanh.Text = phanh?.Display;
            var nuoc = cbMaNuocSX.SelectedItem as Quan_ly_ban_xe_may_2025.Application.DTOs.ComboBoxDTO;
            txtTenNuocSX.Text = nuoc?.Display;
            var ncc = cbMaNCC.SelectedItem as Quan_ly_ban_xe_may_2025.Application.DTOs.ComboBoxDTO;
            txtNhaCungCap.Text = ncc?.Display;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
