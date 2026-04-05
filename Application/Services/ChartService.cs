using System.Data;
using System.Globalization;
using System.Windows.Forms.DataVisualization.Charting;
using System.Drawing;

namespace Quan_ly_ban_xe_may_2025.Application.Services
{
    public static class ChartService
    {
        public static Chart CreateDoanhThuChart(DataTable dt, string title)
        {
            var chart = new Chart();
            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.ChartAreas.Add(new ChartArea("Main"));

            var series = new Series("Tổng tiền theo tháng")
            {
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.String,
                IsValueShownAsLabel = true
            };

            foreach (DataRow row in dt.Rows)
            {
                string thang = row[0].ToString();
                decimal tongTien = decimal.Parse(row[1].ToString(), NumberStyles.AllowThousands, new CultureInfo("vi-VN"));
                int pointIndex = series.Points.AddXY(thang, tongTien);
                series.Points[pointIndex].Label = tongTien.ToString("N0", new CultureInfo("vi-VN")) + " đ";
            }

            chart.Series.Add(series);
            chart.ChartAreas[0].AxisX.Title = "Tháng";
            chart.ChartAreas[0].AxisY.Title = "Tổng tiền (VNĐ)";
            chart.ChartAreas[0].AxisY.LabelStyle.Format = "#,##0";
            chart.ChartAreas[0].AxisX.Interval = 1;
            chart.Legends.Clear();

            var chartTitle = new Title
            {
                Text = title,
                Font = new Font("Arial", 20, FontStyle.Bold),
                Docking = Docking.Top,
                Alignment = ContentAlignment.MiddleCenter
            };
            chart.Titles.Add(chartTitle);
            chart.Dock = DockStyle.Fill;
            return chart;
        }

        public static Chart CreateChiPhiChart(DataTable dt, string title)
        {
            var chart = new Chart();
            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.ChartAreas.Add(new ChartArea("Main"));

            var series = new Series("Tổng chi phí theo tháng")
            {
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.String,
                IsValueShownAsLabel = true
            };

            foreach (DataRow row in dt.Rows)
            {
                string thang = row[0].ToString();
                decimal tongTien = decimal.Parse(row[1].ToString(), NumberStyles.AllowThousands, new CultureInfo("vi-VN"));
                int pointIndex = series.Points.AddXY(thang, tongTien);
                series.Points[pointIndex].Label = tongTien.ToString("N0", new CultureInfo("vi-VN")) + " đ";
            }

            chart.Series.Add(series);
            chart.ChartAreas[0].AxisX.Title = "Tháng";
            chart.ChartAreas[0].AxisY.Title = "Tổng chi phí (VNĐ)";
            chart.ChartAreas[0].AxisY.LabelStyle.Format = "#,##0";
            chart.ChartAreas[0].AxisX.Interval = 1;
            chart.Legends.Clear();

            var chartTitle = new Title
            {
                Text = title,
                Font = new Font("Arial", 20, FontStyle.Bold),
                Docking = Docking.Top,
                Alignment = ContentAlignment.MiddleCenter
            };
            chart.Titles.Add(chartTitle);
            chart.Dock = DockStyle.Fill;
            return chart;
        }
        public static Chart CreateSanPhamChart(DataTable dt, string title)
        {
            var chart = new Chart();
            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.ChartAreas.Add(new ChartArea("Main"));

            var seriesNhap = new Series("Số lượng nhập")
            {
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.String,
                IsValueShownAsLabel = true
            };
            var seriesBan = new Series("Số lượng bán")
            {
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.String,
                IsValueShownAsLabel = true
            };
            foreach (DataRow row in dt.Rows)
            {
                string tenHang = row[1].ToString();
                decimal soNhap = decimal.Parse(row[2].ToString());
                decimal soBan = decimal.Parse(row[3].ToString());
                int idxNhap = seriesNhap.Points.AddXY(tenHang, soNhap);
                int idxBan = seriesBan.Points.AddXY(tenHang, soBan);
                seriesNhap.Points[idxNhap].Label = soNhap.ToString();
                seriesBan.Points[idxBan].Label = soBan.ToString();
            }
            chart.Series.Add(seriesNhap);
            chart.Series.Add(seriesBan);
            chart.ChartAreas[0].AxisX.Title = "Sản phẩm";
            chart.ChartAreas[0].AxisY.Title = "Số lượng";
            chart.ChartAreas[0].AxisX.Interval = 1;
            chart.Legends.Clear();
            var chartTitle = new Title
            {
                Text = title,
                Font = new Font("Arial", 20, FontStyle.Bold),
                Docking = Docking.Top,
                Alignment = ContentAlignment.MiddleCenter
            };
            chart.Titles.Add(chartTitle);
            chart.Dock = DockStyle.Fill;
            return chart;
        }
        public static Chart CreateNhanVienChart(DataTable dt, string title)
        {
            var chart = new Chart();
            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.ChartAreas.Add(new ChartArea("Main"));
            var series = new Series("Tổng tiền bán")
            {
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.String,
                IsValueShownAsLabel = true
            };
            foreach (DataRow row in dt.Rows)
            {
                string tenNV = row[1].ToString();
                decimal tongTien = decimal.Parse(row[3].ToString());
                int idx = series.Points.AddXY(tenNV, tongTien);
                series.Points[idx].Label = tongTien.ToString("N0", new CultureInfo("vi-VN")) + " đ";
            }
            chart.Series.Add(series);
            chart.ChartAreas[0].AxisX.Title = "Nhân viên";
            chart.ChartAreas[0].AxisY.Title = "Tổng tiền bán (VNĐ)";
            chart.ChartAreas[0].AxisY.LabelStyle.Format = "#,##0";
            chart.ChartAreas[0].AxisX.Interval = 1;
            chart.Legends.Clear();
            var chartTitle = new Title
            {
                Text = title,
                Font = new Font("Arial", 20, FontStyle.Bold),
                Docking = Docking.Top,
                Alignment = ContentAlignment.MiddleCenter
            };
            chart.Titles.Add(chartTitle);
            chart.Dock = DockStyle.Fill;
            return chart;
        }
        public static Chart CreateHoaDonChart(DataTable dt, string title)
        {
            var chart = new Chart();
            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.ChartAreas.Add(new ChartArea("Main"));
            var series = new Series("Tổng tiền hóa đơn")
            {
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.String,
                IsValueShownAsLabel = true
            };
            foreach (DataRow row in dt.Rows)
            {
                string ma = row[0].ToString();
                decimal tongTien = decimal.Parse(row[3].ToString());
                int idx = series.Points.AddXY(ma, tongTien);
                series.Points[idx].Label = tongTien.ToString("N0", new CultureInfo("vi-VN")) + " đ";
            }
            chart.Series.Add(series);
            chart.ChartAreas[0].AxisX.Title = "Mã hóa đơn";
            chart.ChartAreas[0].AxisY.Title = "Tổng tiền (VNĐ)";
            chart.ChartAreas[0].AxisY.LabelStyle.Format = "#,##0";
            chart.ChartAreas[0].AxisX.Interval = 1;
            chart.Legends.Clear();
            var chartTitle = new Title
            {
                Text = title,
                Font = new Font("Arial", 20, FontStyle.Bold),
                Docking = Docking.Top,
                Alignment = ContentAlignment.MiddleCenter
            };
            chart.Titles.Add(chartTitle);
            chart.Dock = DockStyle.Fill;
            return chart;
        }
    }
}
