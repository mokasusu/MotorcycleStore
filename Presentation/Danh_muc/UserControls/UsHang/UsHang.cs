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
using Quan_ly_ban_xe_may_2025.Application.Services;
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
        private readonly HangService _hangService = new HangService();
        private List<Hang> dsHang = new List<Hang>();
        private void UsHang_Load(object sender, EventArgs e)
        {
            LoadData();
            cbTieuChiTimKiem.SelectedIndex = 0;
        }

        private void LoadData()
        {
            dsHang = _hangService.GetAll();
            dataGridViewDMHang.DataSource = dsHang.Select(h => new {
                MaHang = h.MaHang,
                TenHang = h.TenHang,
                NamSX = h.NamSX,
                PhanKhoi = h.PhanKhoi,
                SoLuong = h.SoLuong,
                DonGiaNhap = h.DonGiaNhap,
                DonGiaBan = h.DonGiaBan,
                ThoiGianBaoHanh = h.ThoiGianBaoHanh
            }).ToList();
        }
        int tieuChiTimKiem;
        private void cbTieuChiTimKiem_SelectedIndexChanged(object sender, EventArgs e)
        {
            tieuChiTimKiem = cbTieuChiTimKiem.SelectedIndex;
            txtTimKiem.Text = "";
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim().ToLower();
            IEnumerable<Hang> filtered = dsHang;
            switch (tieuChiTimKiem)
            {
                case 0: filtered = dsHang.Where(h => h.MaHang.ToLower().Contains(keyword)); break;
                case 1: filtered = dsHang.Where(h => h.TenHang.ToLower().Contains(keyword)); break;
                case 2: filtered = dsHang.Where(h => h.NamSX.ToString().Contains(keyword)); break;
                case 3: filtered = dsHang.Where(h => h.PhanKhoi.ToString().Contains(keyword)); break;
                case 4: filtered = dsHang.Where(h => h.SoLuong.ToString().Contains(keyword)); break;
                case 5: filtered = dsHang.Where(h => h.DonGiaBan.ToString().Contains(keyword)); break;
                case 6: filtered = dsHang.Where(h => h.DonGiaNhap.ToString().Contains(keyword)); break;
                case 7: filtered = dsHang.Where(h => h.ThoiGianBaoHanh.ToString().Contains(keyword)); break;
            }
            dataGridViewDMHang.DataSource = filtered.Select(h => new {
                MaHang = h.MaHang,
                TenHang = h.TenHang,
                NamSX = h.NamSX,
                PhanKhoi = h.PhanKhoi,
                SoLuong = h.SoLuong,
                DonGiaNhap = h.DonGiaNhap,
                DonGiaBan = h.DonGiaBan,
                ThoiGianBaoHanh = h.ThoiGianBaoHanh
            }).ToList();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            frmHang_Them frmHang_Them = new frmHang_Them();
            frmHang_Them.ShowDialog();
            LoadData();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridViewDMHang.Rows.Count == 0)
            {
                MessageBox.Show("Bảng không có dữ liệu", "Thông báo");
                return;
            }
            DataGridViewRow selectedRow = dataGridViewDMHang.CurrentRow;
            string maHang = selectedRow.Cells[0].Value.ToString();
            var hang = dsHang.FirstOrDefault(h => h.MaHang == maHang);
            if (hang != null)
            {
                frmHang_Sua frmHang_Sua = new frmHang_Sua(hang);
                frmHang_Sua.ShowDialog();
                LoadData();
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
            string maHang = selectedRow.Cells[0].Value.ToString();
            DialogResult rs = MessageBox.Show("Bạn có muốn xóa loại xe này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rs == DialogResult.Yes)
            {
                _hangService.Delete(maHang);
                LoadData();
            }
        }

        private void btnExcelHang_Click(object sender, EventArgs e)
        {
            var dt = ToDataTable(dsHang);
            Quan_ly_ban_xe_may_2025.Application.Helpers.ExcelHelper.ExportDataTableToExcel(dt, "Danh sách hàng");
        }

        // Helper chuyển List<Hang> sang DataTable
        private DataTable ToDataTable(List<Hang> list)
        {
            var dt = new DataTable();
            dt.Columns.Add("Mã hàng");
            dt.Columns.Add("Tên hàng");
            dt.Columns.Add("Mã loại");
            dt.Columns.Add("Mã hãng SX");
            dt.Columns.Add("Mã màu");
            dt.Columns.Add("Năm SX", typeof(int));
            dt.Columns.Add("Mã phanh");
            dt.Columns.Add("Mã NCC");
            dt.Columns.Add("Phân khối", typeof(int));
            dt.Columns.Add("Dung tích bình xăng", typeof(decimal));
            dt.Columns.Add("Mã nước SX");
            dt.Columns.Add("Số lượng", typeof(int));
            dt.Columns.Add("Đơn giá nhập", typeof(decimal));
            dt.Columns.Add("Đơn giá bán", typeof(decimal));
            dt.Columns.Add("Thời gian bảo hành", typeof(int));
            foreach (var h in list)
            {
                dt.Rows.Add(h.MaHang, h.TenHang, h.MaLoai, h.MaHangSX, h.MaMau, h.NamSX, h.MaPhanh, h.MaNcc, h.PhanKhoi, h.DungTichBinhXang, h.MaNuocSX, h.SoLuong, h.DonGiaNhap, h.DonGiaBan, h.ThoiGianBaoHanh);
            }
            return dt;
        }

        private void btnXemHang_Click(object sender, EventArgs e)
        {
            if (dataGridViewDMHang.Rows.Count == 0)
            {
                MessageBox.Show("Bảng không có dữ liệu", "Thông báo");
                return;
            }
            DataGridViewRow selectedRow = dataGridViewDMHang.CurrentRow;
            string maHang = selectedRow.Cells[0].Value.ToString();
            var hang = dsHang.FirstOrDefault(h => h.MaHang == maHang);
            if (hang != null)
            {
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
