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

namespace Quan_ly_ban_xe_may_2025.Views.FormDMHang
{
    public partial class frmHang_Xem : Form
    {
        public frmHang_Xem(DMHang hang)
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
        SqlFunctions sqlFunctions = new SqlFunctions();
        private void frmHang_Xem_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            String selectTblTheLoai = "select * from tblTheLoai";
            String selectTblMauSac = "select * from tblMauSac";
            String selectTblNuocSX = "select * from tblNuocSX";
            String selectTblPhanhXe = "select * from tblPhanhXe";
            String selectTblHangSX = "select * from tblHangSX";
            String selectTblNcc = "select * from tblNhaCungCap";
            sqlFunctions.loadComboBox(dt, cbMaLoai, selectTblTheLoai, "MaLoai", "MaLoai");
            sqlFunctions.loadComboBox(dt, cbMaMau, selectTblMauSac, "MaMau", "MaMau");
            sqlFunctions.loadComboBox(dt, cbMaNuocSX, selectTblNuocSX, "MaNuocSX", "MaNuocSX");
            sqlFunctions.loadComboBox(dt, cbMaPhanh, selectTblPhanhXe, "MaPhanh", "MaPhanh");
            sqlFunctions.loadComboBox(dt, cbMaHangSX, selectTblHangSX, "MaHangSX", "MaHangSX");
            sqlFunctions.loadComboBox(dt, cbMaNCC, selectTblNcc, "MaNCC", "MaNCC");
            cbMaLoai.Text = maLoai;
            cbMaMau.Text = maMau;
            cbMaNuocSX.Text = maNuocSX;
            cbMaHangSX.Text = maHangSX;
            cbMaPhanh.Text = maPhanh;
            cbMaNCC.Text = maNCC;

            string maHang = txtMaHang.Text;
            SqlFunctions.HienThiAnhTheoMaHang(pictureBox1, maHang, "ProductImages");

            DataRowView drvLoai = cbMaLoai.SelectedItem as DataRowView;
            txtTenLoai.Text = drvLoai.Row["TenLoai"].ToString();
            DataRowView drvHangSX = cbMaHangSX.SelectedItem as DataRowView;
            txtHangSX.Text = drvHangSX.Row["TenHangSX"].ToString();
            DataRowView drvMau = cbMaMau.SelectedItem as DataRowView;
            txtTenMau.Text = drvMau.Row["TenMau"].ToString();
            DataRowView drvMaPhanh = cbMaPhanh.SelectedItem as DataRowView;
            txtTenPhanh.Text = drvMaPhanh.Row["TenPhanh"].ToString();
            DataRowView drvNuocSX = cbMaNuocSX.SelectedItem as DataRowView;
            txtTenNuocSX.Text = drvNuocSX.Row["TenNuocSX"].ToString();
            DataRowView drvNCC = cbMaNCC.SelectedItem as DataRowView;
            txtNhaCungCap.Text = drvNCC.Row["TenNCC"].ToString();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
