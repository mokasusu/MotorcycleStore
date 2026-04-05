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
using Quan_ly_ban_xe_may_2025.Infrastructure.Repositories;
using Quan_ly_ban_xe_may_2025.Application.Services;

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

        public void loadDGV()
        {
            dataGridView1.RowHeadersVisible = false;
            var doanhThu = ChartRepo.GetDoanhThuTheoThang();
            var chiPhi = ChartRepo.GetChiPhiTheoThang();
            decimal tongLuong = decimal.Parse(ChartRepo.GetTongLuongNhanVien().Replace(".", "").Replace(",", ""));

            DataTable dt = new DataTable();
            dt.Columns.Add("Thang", typeof(string));
            dt.Columns.Add("Tổng bán", typeof(decimal));
            dt.Columns.Add("Tổng nhập", typeof(decimal));
            dt.Columns.Add("Lợi nhuận", typeof(decimal));

            var months = Enumerable.Range(1, 12).Select(m => m.ToString("D2") + "/2025").ToList();
            foreach (var thang in months)
            {
                var rowDoanhThu = doanhThu.AsEnumerable().FirstOrDefault(r => r.Field<string>(0).StartsWith(thang.Substring(0,2)));
                var rowChiPhi = chiPhi.AsEnumerable().FirstOrDefault(r => r.Field<string>(0).StartsWith(thang.Substring(0,2)));
                decimal tongBan = rowDoanhThu != null ? Convert.ToDecimal(rowDoanhThu[1]) : 0;
                decimal tongNhap = rowChiPhi != null ? Convert.ToDecimal(rowChiPhi[1]) : 0;
                decimal loiNhuan = tongBan - tongNhap - tongLuong;
                dt.Rows.Add(thang.Substring(0,2), tongBan, tongNhap, loiNhuan);
            }
            dataGridView1.DataSource = dt;
            dataGridView1.Columns["Thang"].HeaderText = "Tháng";
        }

        private void LoadChart()
        {
            var dt = ChartRepo.GetDoanhThuTheoThang();
            var chart = ChartService.CreateDoanhThuChart(dt, "Thống kê doanh thu năm " + DateTime.Now.Year);
            panel1.Controls.Clear();
            panel1.Controls.Add(chart);
        }

        public void tinhDoanhThu()
        {
            var doanhThu = ChartRepo.GetDoanhThuTheoThang();
            decimal tongDoanhThu = doanhThu.AsEnumerable().Sum(r => Convert.ToDecimal(r[1]));
            CultureInfo culture = new CultureInfo("vi-VN");
            label1.Text += tongDoanhThu.ToString("C0", culture);
        }
        public void tinhLoiNhuan()
        {
            var doanhThu = ChartRepo.GetDoanhThuTheoThang();
            var chiPhi = ChartRepo.GetChiPhiTheoThang();
            decimal tongLuong = decimal.Parse(ChartRepo.GetTongLuongNhanVien().Replace(".", "").Replace(",", ""));
            decimal tongBan = doanhThu.AsEnumerable().Sum(r => Convert.ToDecimal(r[1]));
            decimal tongNhap = chiPhi.AsEnumerable().Sum(r => Convert.ToDecimal(r[1]));
            decimal loiNhuan = tongBan - tongNhap - tongLuong;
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
    }

}
