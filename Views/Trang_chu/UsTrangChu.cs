using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Windows.Forms.DataVisualization.Charting;
using Quan_ly_ban_xe_may_2025.Functions;

namespace Quan_ly_ban_xe_may_2025.Views
{
    public partial class UsTrangChu : UserControl
    {
        public UsTrangChu()
        {
            InitializeComponent();
        }

        SqlFunctions sqlFunctions = new SqlFunctions();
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
            string monthString = today.Month.ToString("D2");
            string yearString = today.Year.ToString();

            string select = $"SELECT Thang, TongDoanhThu FROM vw_DoanhThuTheoThang WHERE SUBSTRING(Thang, 6, 2) != '{monthString}'";
            // Tạo chart
            Chart chart = new Chart();
            chart.Dock = DockStyle.Fill;
            chart.Titles.Add($"BIỂU ĐỒ DOANH THU NĂM {yearString}");
            // Khu vực vẽ
            ChartArea chartArea = new ChartArea("ChartArea1");
            chartArea.AxisY.Title = "Doanh thu (VNĐ)";
            chartArea.AxisY.LabelStyle.Format = "#,##0"; // định dạng triệu
            chart.ChartAreas.Add(chartArea);
            // Series
            Series series = new Series("Doanh thu");
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;
            series.LabelFormat = "#,##0"; // định dạng số cột
            chart.Series.Add(series);
            // Lấy dữ liệu
            DataTable dt = SqlFunctions.GetDataToTable(select);
            // Biến đổi trục X thành "Tháng n"
            foreach (DataRow row in dt.Rows)
            {
                string thang = Convert.ToString(row["Thang"]);
                string tenThang = $"Tháng {Convert.ToInt32(thang.Substring(5, 2))}";
                Decimal doanhThu = Convert.ToDecimal(row["TongDoanhThu"]);

                series.Points.AddXY(tenThang, doanhThu);
            }
            // Xóa dữ liệu cũ nếu cần
            panelDoanhThu.Controls.Clear();
            panelDoanhThu.Controls.Add(chart);
        }
        private void Load_lbDoanhThu()
        {
            string select = $"SELECT Thang, TongDoanhThu FROM vw_DoanhThuTheoThang WHERE SUBSTRING(Thang, 6, 2) = '{monthString}'";
            string donVi = " VNĐ";
            lbTitle.Text = $"TỔNG QUAN THÁNG {monthString}";
            DataTable dt = SqlFunctions.GetDataToTable(select);
            if (dt.Rows.Count > 0)
            {
                string doanhThu = dt.Rows[0]["TongDoanhThu"].ToString();
                doanhThu = String.Format("{0:#,##0}", Convert.ToDecimal(doanhThu));
                lbDoanhThu.Text = $"{doanhThu} {donVi}";
            }
            else
            {
                lbDoanhThu.Text = $"0 {donVi}";
            }
        }
        private void Load_SoKH()
        {
            string select = "SELECT COUNT(*) FROM tblKhachHang";
            string soKH = sqlFunctions.SelectDatabase(select).ToString();
            soKH = String.Format("{0:#,##0}", Convert.ToDecimal(soKH));
            label3.Text = soKH;
        }
        private void Load_SoNV()
        {
            string select = "SELECT COUNT(*) FROM tblNhanVien";
            string soNV = sqlFunctions.SelectDatabase(select).ToString();
            soNV = String.Format("{0:#,##0}", Convert.ToDecimal(soNV));
            label5.Text = soNV;
        }
        private void Load_SoMatHang()
        {
            string select = "SELECT COUNT(*) FROM tblDMHang";
            string soHang = sqlFunctions.SelectDatabase(select).ToString();
            soHang = String.Format("{0:#,##0}", Convert.ToDecimal(soHang));
            label7.Text = soHang;
        }
        private void Load_SoNCC()
        {
            string select = "SELECT COUNT(*) FROM tblNhaCungCap";
            string soNCC = sqlFunctions.SelectDatabase(select).ToString();
            soNCC = String.Format("{0:#,##0}", Convert.ToDecimal(soNCC));
            label9.Text = soNCC;
        }
        private void Load_dgvXeBanChay()
        {
            string select = "SELECT * FROM vw_Top5XeBanChayNhatNam ORDER BY TongSoLuong DESC";

            DataTable dt = SqlFunctions.GetDataToTable(select);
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
                string maHang = row.Cells[0].Value.ToString();
                SqlFunctions.HienThiAnhTheoMaHang(pictureBox1, maHang);
            }
        }
        private void Load_dgvNhanVien() 
        {
            string select = $"SELECT MaNV, TenNV, TongDoanhSo FROM vw_DoanhSoNhanVien_TheoThang WHERE SUBSTRING(Thang, 6, 2) = '{monthString}' ORDER BY TongDoanhSo DESC";
            DataTable dt = SqlFunctions.GetDataToTable(select);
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
            string select = $"SELECT MaKhach, TenKhach, TongTienMua FROM vw_TongTienKhachHang_TheoThang WHERE SUBSTRING(Thang, 6, 2) = '{monthString}' ORDER BY TongTienMua DESC";
            DataTable dt = SqlFunctions.GetDataToTable(select);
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
            string select = $"SELECT COUNT(*) FROM tblHoaDonBan WHERE MONTH(NgayBan) = {today.Month}";
            string soDH = sqlFunctions.SelectDatabase(select).ToString();
            soDH = String.Format("{0:#,##0}", Convert.ToDecimal(soDH));
            label17.Text = soDH;
        }
        private void Load_SoKhachMua()
        {
            string select = $"SELECT COUNT(DISTINCT MaKhach) FROM tblHoaDonBan WHERE MONTH(NgayBan) = {today.Month}";
            string soKHMua = sqlFunctions.SelectDatabase(select).ToString();
            soKHMua = String.Format("{0:#,##0}", Convert.ToDecimal(soKHMua));
            label19.Text = soKHMua;
        }
    }
}
