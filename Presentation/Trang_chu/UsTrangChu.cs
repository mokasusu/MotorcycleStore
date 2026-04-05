using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Quan_ly_ban_xe_may_2025.Application.Services;

namespace Quan_ly_ban_xe_may_2025.Views
{
    public partial class UsTrangChu : UserControl
    {

        // Services
        private readonly ThongKeService _thongKeService = new ThongKeService();
        private readonly HangService _hangService = new HangService();
        private readonly KhachHangService _khachHangService = new KhachHangService();
        private readonly NhanVienService _nhanVienService = new NhanVienService();
        private readonly NCCService _nccService = new NCCService();
        private readonly HDBService _hdbService = new HDBService();

        public UsTrangChu()
        {
            InitializeComponent();
        }

        DateTime today = DateTime.Now;
        string monthString = DateTime.Now.Month.ToString("D2");
        private void UsTrangChu_Load(object sender, EventArgs e)
        {
            Load_lbDoanhThu();
            Chart_DoanhThuTheoThang();
            Load_SoKH();
            Load_SoNV();
            Load_SoMatHang();
            Load_SoNCC();
            Load_dgvXeBanChay();
            Load_dgvNhanVien();
            Load_dgvKhachHang();
            Load_SoDH();
            Load_SoKhachMua();
        }

        private void Chart_DoanhThuTheoThang()
        {
            // Use ChartService to create chart from ChartRepo
            var dt = Quan_ly_ban_xe_may_2025.Infrastructure.Repositories.ChartRepo.GetDoanhThuTheoThang();
            var chart = ChartService.CreateDoanhThuChart(dt, $"BIỂU ĐỒ DOANH THU NĂM {today.Year}");
            panelDoanhThu.Controls.Clear();
            panelDoanhThu.Controls.Add(chart);
        }
        private void Load_lbDoanhThu()
        {
            // Use ChartRepo for monthly revenue
            var dt = Quan_ly_ban_xe_may_2025.Infrastructure.Repositories.ChartRepo.GetDoanhThuTheoThang();
            string donVi = " VNĐ";
            lbTitle.Text = $"TỔNG QUAN THÁNG {monthString}";
            if (dt.Rows.Count > 0)
            {
                // Find current month
                string doanhThu = "0";
                foreach (System.Data.DataRow row in dt.Rows)
                {
                    string thang = row[0]?.ToString()?.Substring(0, 2) ?? "";
                    if (thang == monthString)
                    {
                        doanhThu = row[1]?.ToString() ?? "0";
                        break;
                    }
                }
                if (!Decimal.TryParse(doanhThu, out var doanhThuVal)) doanhThuVal = 0;
                string doanhThuStr = String.Format("{0:#,##0}", doanhThuVal);
                lbDoanhThu.Text = $"{doanhThuStr} {donVi}";
            }
            else
            {
                lbDoanhThu.Text = $"0 {donVi}";
            }
        }
        private void Load_SoKH()
        {
            int soKH = _khachHangService.GetAll().Count;
            label3.Text = soKH.ToString("N0");
        }
        private void Load_SoNV()
        {
            int soNV = _nhanVienService.GetAll().Count;
            label5.Text = soNV.ToString("N0");
        }
        private void Load_SoMatHang()
        {
            int soHang = _hangService.GetAll().Count;
            label7.Text = soHang.ToString("N0");
        }
        private void Load_SoNCC()
        {
            int soNCC = _nccService.GetAll().Count;
            label9.Text = soNCC.ToString("N0");
        }
        private void Load_dgvXeBanChay()
        {
            // No direct SQL view, so show top 5 products by sales from ChiTietHDBRepo
            var allHDB = _hdbService.GetAll();
            var allChiTiet = new Quan_ly_ban_xe_may_2025.Infrastructure.Repositories.ChiTietHDBRepo().GetAll();
            var allHang = _hangService.GetAll();
            var top = allChiTiet
                .GroupBy(x => x.MaHang)
                .Select(g => new {
                    MaHang = g.Key,
                    TenHang = allHang.FirstOrDefault(h => h.MaHang == g.Key)?.TenHang ?? g.Key,
                    TongSoLuong = g.Sum(x => x.SoLuong)
                })
                .OrderByDescending(x => x.TongSoLuong)
                .Take(5)
                .ToList();
            var dt = new System.Data.DataTable();
            dt.Columns.Add("MaHang");
            dt.Columns.Add("TenHang");
            dt.Columns.Add("TongSoLuong", typeof(int));
            foreach (var item in top)
                dt.Rows.Add(item.MaHang, item.TenHang, item.TongSoLuong);
            dgvXeBanChay.DataSource = dt;
            if (dgvXeBanChay.Columns.Count > 0)
            {
                dgvXeBanChay.Columns[0].Visible = false;
                dgvXeBanChay.Columns[1].HeaderText = "Tên hàng";
                dgvXeBanChay.Columns[2].HeaderText = "Số lượng bán";
                dgvXeBanChay.Columns[1].Width = 200;
                dgvXeBanChay.Columns[2].Width = 100;
            }
            dgvXeBanChay.ClearSelection();
            if (dgvXeBanChay.Rows.Count > 0)
            {
                dgvXeBanChay.Rows[0].Selected = true;
                dgvXeBanChay.CurrentCell = dgvXeBanChay[1, 0];
                DataGridViewCellEventArgs args = new DataGridViewCellEventArgs(1, 0);
                dgvXeBanChay_CellClick(dgvXeBanChay, args);
            }
            dgvXeBanChay.ReadOnly = true;
        }
        private void dgvXeBanChay_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvXeBanChay.Rows[e.RowIndex];
                object? cellValue = row.Cells[0].Value;
                string? maHang = cellValue?.ToString();
                if (!string.IsNullOrEmpty(maHang))
                {
                    Application.Helpers.ImageHelper.ShowImageByMaHang(pictureBox1, maHang);
                }
            }
        }
        private void Load_dgvNhanVien()
        {
            // Show top NV by sales this month
            var allHDB = _hdbService.GetAll().Where(h => h.NgayMua.Month == today.Month && h.NgayMua.Year == today.Year).ToList();
            var allNV = _nhanVienService.GetAll();
            var dt = new System.Data.DataTable();
            dt.Columns.Add("MaNV");
            dt.Columns.Add("TenNV");
            dt.Columns.Add("TongDoanhSo", typeof(decimal));
            var query = allHDB
                .GroupBy(h => h.MaNV)
                .Select(g => new {
                    MaNV = g.Key,
                    TenNV = allNV.FirstOrDefault(nv => nv.MaNV == g.Key)?.TenNV ?? g.Key,
                    TongDoanhSo = g.Sum(x => x.TongTien)
                })
                .OrderByDescending(x => x.TongDoanhSo)
                .ToList();
            foreach (var item in query)
                dt.Rows.Add(item.MaNV, item.TenNV, item.TongDoanhSo);
            dgvNhanVien.DataSource = dt;
            if (dgvNhanVien.Columns.Count > 0)
            {
                dgvNhanVien.Columns[0].HeaderText = "Mã NV";
                dgvNhanVien.Columns[1].HeaderText = "Tên NV";
                dgvNhanVien.Columns[2].HeaderText = "Doanh số";
                dgvNhanVien.Columns[2].DefaultCellStyle.Format = "#,##0";
            }
            dgvNhanVien.ReadOnly = true;
        }
        private void Load_dgvKhachHang()
        {
            // Show top KH by total purchase this month
            var allHDB = _hdbService.GetAll().Where(h => h.NgayMua.Month == today.Month && h.NgayMua.Year == today.Year).ToList();
            var allKH = _khachHangService.GetAll();
            var dt = new System.Data.DataTable();
            dt.Columns.Add("MaKhach");
            dt.Columns.Add("TenKhach");
            dt.Columns.Add("TongTienMua", typeof(decimal));
            var query = allHDB
                .GroupBy(h => h.MaKH)
                .Select(g => new {
                    MaKhach = g.Key,
                    TenKhach = allKH.FirstOrDefault(kh => kh.MaKH == g.Key)?.Ten ?? g.Key,
                    TongTienMua = g.Sum(x => x.TongTien)
                })
                .OrderByDescending(x => x.TongTienMua)
                .ToList();
            foreach (var item in query)
                dt.Rows.Add(item.MaKhach, item.TenKhach, item.TongTienMua);
            dgvKhachHang.DataSource = dt;
            if (dgvKhachHang.Columns.Count > 0)
            {
                dgvKhachHang.Columns[0].HeaderText = "Mã KH";
                dgvKhachHang.Columns[1].HeaderText = "Tên khách";
                dgvKhachHang.Columns[2].HeaderText = "Tổng mua";
                dgvKhachHang.Columns[2].DefaultCellStyle.Format = "#,##0";
            }
            dgvKhachHang.ReadOnly = true;
        }
        private void Load_SoDH()
        {
            int soDH = _hdbService.GetAll().Count(h => h.NgayMua.Month == today.Month && h.NgayMua.Year == today.Year);
            label17.Text = soDH.ToString("N0");
        }
        private void Load_SoKhachMua()
        {
            var allHDB = _hdbService.GetAll().Where(h => h.NgayMua.Month == today.Month && h.NgayMua.Year == today.Year);
            int soKHMua = allHDB.Select(h => h.MaKH).Distinct().Count();
            label19.Text = soKHMua.ToString("N0");
        }
    }
}
