using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Quan_ly_ban_xe_may_2025.Functions;

namespace Quan_ly_ban_xe_may_2025.Views.UsThongke
{
    public partial class UsThongKeDoanhThu : UserControl
    {
        public UsThongKeDoanhThu()
        {
            InitializeComponent();
            LoadChart();
            tinhDoanhThu();
            tinhLoiNhuan();
            loadDGV();
        }

        Chart chart1 = new Chart();
        DataTable dt = new DataTable();
        SqlFunctions sqlFunctions = new SqlFunctions();

        public void loadDGV()
        {
            dataGridView1.RowHeadersVisible = false;
            String query = @"
SELECT 
    MONTH(BangThang.Thang) AS 'Thang',
    ISNULL(SUM(HDB.TongTien), 0) AS 'Tổng bán',
    ISNULL(SUM(HDN.TongTien), 0) AS 'Tổng nhập',
    ISNULL(SUM(HDB.TongTien), 0) - ISNULL(SUM(HDN.TongTien), 0) AS 'Lợi nhuận'
FROM
(
    -- Tạo bảng ảo chứa 5 tháng đầu năm 2025
    SELECT CAST('2025-01-01' AS DATE) AS Thang UNION ALL
    SELECT CAST('2025-02-01' AS DATE) UNION ALL
    SELECT CAST('2025-03-01' AS DATE) UNION ALL
    SELECT CAST('2025-04-01' AS DATE) UNION ALL
    SELECT CAST('2025-05-01' AS DATE) UNION ALL
	SELECT CAST('2025-06-01' AS DATE) UNION ALL
	SELECT CAST('2025-07-01' AS DATE) UNION ALL
	SELECT CAST('2025-08-01' AS DATE) UNION ALL
	SELECT CAST('2025-09-01' AS DATE) UNION ALL
	SELECT CAST('2025-10-01' AS DATE) UNION ALL
	SELECT CAST('2025-11-01' AS DATE) UNION ALL
	SELECT CAST('2025-12-01' AS DATE)
) AS BangThang
LEFT JOIN tblHoaDonBan HDB
    ON MONTH(HDB.NgayBan) = MONTH(BangThang.Thang)
    AND YEAR(HDB.NgayBan) = 2025
LEFT JOIN tblHoaDonNhap HDN
    ON MONTH(HDN.NgayNhap) = MONTH(BangThang.Thang)
    AND YEAR(HDN.NgayNhap) = 2025
GROUP BY MONTH(BangThang.Thang)
ORDER BY Thang;";

            sqlFunctions.LoadDataGridView(dt, dataGridView1, query);
            dataGridView1.Columns["Thang"].HeaderText = "Tháng";
            decimal tienLuong = tinhLuong();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    if (decimal.TryParse(row.Cells[3].Value?.ToString(), out decimal value))
                    {
                        row.Cells[3].Value = value - tienLuong;
                    }
                }
            }

        }

        private void LoadChart()
        {
            String query = @"SELECT FORMAT(NgayBan, 'MM/yyyy') AS ThangNam,
                            SUM(TongTien) AS TongTienThang
                            FROM tblHoaDonBan WHERE NgayBan >= DATEFROMPARTS(YEAR(GETDATE()), 1, 1)
                                AND NgayBan < DATEADD(MONTH, 1, EOMONTH(GETDATE()))
                            GROUP BY FORMAT(NgayBan, 'MM/yyyy')
                                ORDER BY MIN(NgayBan);";
            dt = SqlFunctions.GetDataToTable(query);

            decimal tongChiPhi = 0;
            foreach (DataRow row in dt.Rows)
            {
                string tongTienStr = row["TongTienThang"].ToString();
                tongChiPhi += decimal.Parse(tongTienStr, NumberStyles.AllowThousands, new CultureInfo("vi-VN"));
            }

            Chart chart1 = new Chart();
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.ChartAreas.Add(new ChartArea("Main"));

            Series series = new Series("Tổng tiền theo tháng");
            series.ChartType = SeriesChartType.Column;
            series.XValueType = ChartValueType.String;
            series.IsValueShownAsLabel = true;

            foreach (DataRow row in dt.Rows)
            {
                string thang = row["ThangNam"].ToString();
                string tongTienStr = row["TongTienThang"].ToString();

                decimal tongTien = decimal.Parse(tongTienStr, NumberStyles.AllowThousands, new CultureInfo("vi-VN"));

                int pointIndex = series.Points.AddXY(thang, tongTien);
                series.Points[pointIndex].Label = tongTien.ToString("N0", new CultureInfo("vi-VN")) + " đ";
            }

            chart1.Series.Add(series);

            chart1.ChartAreas[0].AxisX.Title = "Tháng";
            chart1.ChartAreas[0].AxisY.Title = "Tổng tiền (VNĐ)";
            chart1.ChartAreas[0].AxisY.LabelStyle.Format = "#,##0";
            chart1.ChartAreas[0].AxisX.Interval = 1;

            chart1.Legends.Clear();

            Title title = new Title();
            title.Text = "Thống kê doanh thu năm " + DateTime.Now.Year.ToString();
            title.Font = new System.Drawing.Font("Arial", 20, System.Drawing.FontStyle.Bold);
            title.Docking = Docking.Top;
            title.Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            chart1.Titles.Add(title);


            // Thêm vào panel
            chart1.Dock = DockStyle.Fill;
            panel1.Controls.Clear();
            panel1.Controls.Add(chart1);
        }

        public void tinhDoanhThu()
        {
            string query = @"select SUM(TongTien) from tblHoaDonBan";
            decimal tongDoanhThu;
            object result = sqlFunctions.SelectDatabase(query);
            CultureInfo culture = new CultureInfo("vi-VN");
            tongDoanhThu = Convert.ToDecimal(result);
            String doanhthu = tongDoanhThu.ToString("C0", culture);
            label1.Text += doanhthu;
        }
        public void tinhLoiNhuan()
        {
            string ban = "select SUM(TongTien) from tblHoaDonBan";
            string nhap = "select SUM(TongTien) from tblHoaDonNhap";
            string luong = @"SELECT SUM(cv.LuongThang)
                                FROM tblNhanVien nv JOIN tblCongViec cv ON nv.MaCV = cv.MaCV";
            object tienBan = sqlFunctions.SelectDatabase(ban);
            object tienNhap = sqlFunctions.SelectDatabase(nhap);
            object tienLuong = sqlFunctions.SelectDatabase(luong);
            DateTime ngayBatDau = new DateTime(2025, 1, 1); // 
            DateTime ngayHienTai = DateTime.Now;
            int soThang = (ngayHienTai.Year - ngayBatDau.Year) * 12 + (ngayHienTai.Month - ngayBatDau.Month);

            decimal loiNhuan = Convert.ToDecimal(tienBan) - Convert.ToDecimal(tienNhap) - Convert.ToDecimal(soThang) * Convert.ToDecimal(tienLuong);

            CultureInfo culture = new CultureInfo("vi-VN");
            txtLoiNhuan.Text += loiNhuan.ToString("C0", culture);
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((dataGridView1.Columns[e.ColumnIndex].Name == "Tổng bán" || dataGridView1.Columns[e.ColumnIndex].Name == "Tổng nhập" || dataGridView1.Columns[e.ColumnIndex].Name == "Lợi nhuận") && e.Value != null)
            {
                if (decimal.TryParse(e.Value.ToString(), out decimal value))
                {
                    CultureInfo culture = new CultureInfo("vi-VN");
                    e.Value = value.ToString("C0", culture);
                    e.FormattingApplied = true;
                }
            }
        }
        public decimal tinhLuong()
        {
            string query = @" SELECT SUM(cv.LuongThang)
                            FROM tblNhanVien nv JOIN tblCongViec cv ON nv.MaCV = cv.MaCV";

            decimal tongLuong;
            object result = sqlFunctions.SelectDatabase(query);
            tongLuong = Convert.ToDecimal(result);
            return tongLuong;
            
        }
    }

}
