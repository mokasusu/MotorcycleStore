using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Functions;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;
using Quan_ly_ban_xe_may_2025.Views.FormDMHang;
// mã, tên, năm sx, phân khối, số lượng , giá nhập, giá bán, bảo hành
namespace Quan_ly_ban_xe_may_2025.Views
{
    public partial class UsHang : UserControl
    {
        public UsHang()
        {
            InitializeComponent();
        }
        DBConnection dbConnection = new DBConnection();
        DataTable dt = new DataTable();
        SqlFunctions sqlFunctions = new SqlFunctions();
        String select = "select MaHang as 'Mã hàng', TenHang as 'Tên hàng', NamSX as 'Năm SX', PhanKhoi as 'Phân khối', " +
            "SoLuong as 'Số lượng', DonGiaNhap as 'Đơn giá nhập', DonGiaBan as 'Đơn giá bán', ThoiGianBaoHanh as 'Thời gian bảo hành' from tblDMHang";
        private void UsHang_Load(object sender, EventArgs e)
        {
            sqlFunctions.LoadDataGridView(dt, dataGridViewDMHang, select);
            cbTieuChiTimKiem.SelectedIndex = 0;
        }
        int tieuChiTimKiem;
        private void cbTieuChiTimKiem_SelectedIndexChanged(object sender, EventArgs e)
        {
            tieuChiTimKiem = cbTieuChiTimKiem.SelectedIndex;
            txtTimKiem.Text = "";
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            String timKiem = "";
            if (tieuChiTimKiem == 0) timKiem = "MaHang";
            if (tieuChiTimKiem == 1) timKiem = "TenHang";
            if (tieuChiTimKiem == 2) timKiem = "NamSX";
            if (tieuChiTimKiem == 3) timKiem = "PhanKhoi";
            if (tieuChiTimKiem == 4) timKiem = "SoLuong";
            if (tieuChiTimKiem == 5) timKiem = "DonGiaBan";
            if (tieuChiTimKiem == 6) timKiem = "DonGiaNhap";
            if (tieuChiTimKiem == 7) timKiem = "ThoiGianBaoHanh";
            String query = "select MaHang as 'Mã hàng', TenHang as 'Tên hàng', NamSX as 'Năm SX', PhanKhoi as 'Phân khối'," +
                "SoLuong as 'Số lượng', DonGiaNhap as 'Đơn giá nhập', DonGiaBan as 'Đơn giá bán', ThoiGianBaoHanh as 'Thời gian bảo hành'" +
                " from tblDMHang" +
                " where " + timKiem + " like N'%" + txtTimKiem.Text.Trim() + "%'";
            dt.Clear();
            sqlFunctions.LoadDataGridView(dt, dataGridViewDMHang, query);

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            frmHang_Them frmHang_Them = new frmHang_Them();
            frmHang_Them.ShowDialog();
            dt.Clear();
            sqlFunctions.LoadDataGridView(dt, dataGridViewDMHang, select);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridViewDMHang.Rows.Count == 0)
            {
                MessageBox.Show("Bảng không có dữ liệu", "Thông báo");
                return;
            }
            DataGridViewRow selectedRow = dataGridViewDMHang.CurrentRow;
            String maHang = selectedRow.Cells[0].Value.ToString();
            String selectRow = "select * from tblDMHang where MaHang = N'" + maHang + "'";
            SqlCommand cmd = new SqlCommand(selectRow, dbConnection.Connect());
            SqlDataReader reader = cmd.ExecuteReader();
            DMHang hang;
            if (reader.Read())
            {
                String ma = reader["MaHang"] == DBNull.Value ? null : reader["MaHang"].ToString();
                String tenHang = reader["TenHang"] == DBNull.Value ? null : reader["TenHang"].ToString();
                String maLoai = reader["MaLoai"] == DBNull.Value ? null : reader["MaLoai"].ToString();
                String maMau = reader["MaMau"] == DBNull.Value ? null : reader["MaMau"].ToString();
                String maHangSX = reader["MaHangSX"] == DBNull.Value ? null : reader["MaHangSX"].ToString();
                String namSX = reader["NamSX"] == DBNull.Value ? null : reader["NamSX"].ToString();
                String maPhanh = reader["MaPhanh"] == DBNull.Value ? null : reader["MaPhanh"].ToString();
                String dungtichXang = reader["DungtichXang"] == DBNull.Value ? null : reader["DungtichXang"].ToString();
                String phanKhoi = reader["PhanKhoi"] == DBNull.Value ? null : reader["PhanKhoi"].ToString();
                String maNuocSX = reader["MaNuocSX"] == DBNull.Value ? null : reader["MaNuocSX"].ToString();
                String soLuong = reader["SoLuong"] == DBNull.Value ? null : reader["SoLuong"].ToString();
                String donGiaNhap = reader["DonGiaNhap"] == DBNull.Value ? null : reader["DonGiaNhap"].ToString();
                String donGiaBan = reader["DonGiaBan"] == DBNull.Value ? null : reader["DonGiaBan"].ToString();
                String thoiGianBaoHanh = reader["ThoiGianBaoHanh"] == DBNull.Value ? null : reader["ThoiGianBaoHanh"].ToString();
                String maNCC = reader["MaNCC"] == DBNull.Value ? null : reader["MaNCC"].ToString();
                hang = new DMHang(ma, tenHang, maLoai, maHangSX, maMau, Convert.ToInt32(namSX), maPhanh, Convert.ToInt32(phanKhoi),
                    Convert.ToDecimal(dungtichXang), maNuocSX, Convert.ToInt32(soLuong), Convert.ToDecimal(donGiaNhap), Convert.ToDecimal(donGiaBan), Convert.ToInt32(thoiGianBaoHanh), maNCC);
                frmHang_Sua frmHang_Sua = new frmHang_Sua(hang);
                frmHang_Sua.ShowDialog();
                sqlFunctions.LoadDataGridView(dt, dataGridViewDMHang, select);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridViewDMHang.Rows.Count == 0)
            {
                MessageBox.Show("Bảng không có dữ liệu", "Thông báo");
                return;
            }
            DataGridViewRow selectedRow = dataGridViewDMHang.CurrentRow;
            String maHang = selectedRow.Cells[0].Value.ToString();

            DialogResult rs = MessageBox.Show("Bạn có muốn xóa loại xe này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rs == DialogResult.Yes)
            {
                String delete = "delete from tblDMHang where MaHang = N'" + maHang + "'";
                sqlFunctions.QueryDatabase(delete);
                dt.Clear();
                sqlFunctions.LoadDataGridView(dt, dataGridViewDMHang, select);
            }
        }
        String selectAllData = "select * from tblDMHang";

        private void btnExcelHang_Click(object sender, EventArgs e)
        {


            dt = SqlFunctions.GetDataToTable(selectAllData);

            SqlFunctions.ExportDataTableToExcel(dt);
        }

        private void btnXemHang_Click(object sender, EventArgs e)
        {

            if (dataGridViewDMHang.Rows.Count == 0)
            {
                MessageBox.Show("Bảng không có dữ liệu", "Thông báo");
                return;
            }
            DataGridViewRow selectedRow = dataGridViewDMHang.CurrentRow;
            String maHang = selectedRow.Cells[0].Value.ToString();
            String selectRow = "select * from tblDMHang where MaHang = N'" + maHang + "'";
            SqlCommand cmd = new SqlCommand(selectRow, dbConnection.Connect());
            SqlDataReader reader = cmd.ExecuteReader();
            DMHang hang;
            if (reader.Read())
            {
                String ma = reader["MaHang"] == DBNull.Value ? null : reader["MaHang"].ToString();
                String tenHang = reader["TenHang"] == DBNull.Value ? null : reader["TenHang"].ToString();
                String maLoai = reader["MaLoai"] == DBNull.Value ? null : reader["MaLoai"].ToString();
                String maMau = reader["MaMau"] == DBNull.Value ? null : reader["MaMau"].ToString();
                String maHangSX = reader["MaHangSX"] == DBNull.Value ? null : reader["MaHangSX"].ToString();
                String namSX = reader["NamSX"] == DBNull.Value ? null : reader["NamSX"].ToString();
                String maPhanh = reader["MaPhanh"] == DBNull.Value ? null : reader["MaPhanh"].ToString();
                String dungtichXang = reader["DungtichXang"] == DBNull.Value ? null : reader["DungtichXang"].ToString();
                String phanKhoi = reader["PhanKhoi"] == DBNull.Value ? null : reader["PhanKhoi"].ToString();
                String maNuocSX = reader["MaNuocSX"] == DBNull.Value ? null : reader["MaNuocSX"].ToString();
                String soLuong = reader["SoLuong"] == DBNull.Value ? null : reader["SoLuong"].ToString();
                String donGiaNhap = reader["DonGiaNhap"] == DBNull.Value ? null : reader["DonGiaNhap"].ToString();
                String donGiaBan = reader["DonGiaBan"] == DBNull.Value ? null : reader["DonGiaBan"].ToString();
                String thoiGianBaoHanh = reader["ThoiGianBaoHanh"] == DBNull.Value ? null : reader["ThoiGianBaoHanh"].ToString();
                String maNCC = reader["MaNCC"] == DBNull.Value ? null : reader["MaNCC"].ToString();
                hang = new DMHang(ma, tenHang, maLoai, maHangSX, maMau, Convert.ToInt32(namSX), maPhanh, Convert.ToInt32(phanKhoi),
                    Convert.ToDecimal(dungtichXang), maNuocSX, Convert.ToInt32(soLuong), Convert.ToDecimal(donGiaNhap), Convert.ToDecimal(donGiaBan), Convert.ToInt32(thoiGianBaoHanh), maNCC);
                frmHang_Xem xemHang = new frmHang_Xem(hang);
                xemHang.ShowDialog();
            }
        }

        private void dataGridViewDMHang_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((dataGridViewDMHang.Columns[e.ColumnIndex].Name == "Đơn giá nhập" || dataGridViewDMHang.Columns[e.ColumnIndex].Name == "Đơn giá bán") && e.Value != null)
            {
                if (decimal.TryParse(e.Value.ToString(), out decimal value))
                {
                    CultureInfo culture = new CultureInfo("vi-VN");
                    e.Value = value.ToString("C0", culture);
                    e.FormattingApplied = true;
                }
            }
        }
    }
}
