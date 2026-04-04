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
using System.Windows.Forms.DataVisualization.Charting;
using Quan_ly_ban_xe_may_2025.Functions;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Quan_ly_ban_xe_may_2025.Views.UsThongke
{
    public partial class UsThongKeChiPhi : UserControl
    {

        public UsThongKeChiPhi()
        {
            InitializeComponent();

        }
        DataTable dt = new DataTable();
        SqlFunctions sqlFunctions = new SqlFunctions();
        Chart chart1 = new Chart();
        DBConnection dBConnection = new DBConnection();
        private void UsThongKeChiPhi_Load(object sender, EventArgs e)
        {
            LoadChart();
            tinhLuong();
        }
        private void LoadChart()
        {
            String query = @"SELECT FORMAT(NgayNhap, 'MM/yyyy') AS ThangNam,
                            FORMAT(SUM(TongTien), 'N0', 'vi-VN') AS TongTienThang
                            FROM tblHoaDonNhap WHERE NgayNhap >= '2025-01-01'
                            AND NgayNhap < DATEADD(MONTH, 1, CAST(EOMONTH(GETDATE()) AS DATE)) 
                            GROUP BY FORMAT(NgayNhap, 'MM/yyyy')
                            ORDER BY MIN(NgayNhap);";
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
            title.Text = "Thống kê chi phí nhập hàng " + DateTime.Now.Year.ToString();
            title.Font = new System.Drawing.Font("Arial", 20, System.Drawing.FontStyle.Bold);
            title.Docking = Docking.Top;
            title.Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            chart1.Titles.Add(title);

            label1.Text = "Tổng chi phí nhập : " + tongChiPhi.ToString("N0", new CultureInfo("vi-VN")) + " đ";


            // Thêm vào panel
            chart1.Dock = DockStyle.Fill;
            panel1.Controls.Clear();
            panel1.Controls.Add(chart1);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        public void tinhLuong()
        {
            string query = @"SELECT FORMAT(SUM(cv.LuongThang), 'N0', 'vi-VN') AS TongLuong
                            FROM tblNhanVien nv JOIN tblCongViec cv ON nv.MaCV = cv.MaCV";

            string tongLuong = "";
            object result = sqlFunctions.SelectDatabase(query);
            tongLuong = result as string;
            label2.Text += tongLuong;
        }
    }
}
