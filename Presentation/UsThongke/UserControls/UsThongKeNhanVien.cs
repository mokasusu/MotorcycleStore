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
using Quan_ly_ban_xe_may_2025.Application.Services;
using Quan_ly_ban_xe_may_2025.Infrastructure.Repositories;

namespace Quan_ly_ban_xe_may_2025.Views.UsThongke
{
    public partial class UsThongKeNhanVien : UserControl
    {
        public UsThongKeNhanVien()
        {
            InitializeComponent();
        }
        private void UsThongKeNhanVien_Load(object sender, EventArgs e)
        {
            LoadChart();
        }
        private void LoadChart()
        {
            string tuNgay = dtpTuNgay.Value.ToString("yyyy-MM-dd");
            string denNgay = dtpDenNgay.Value.ToString("yyyy-MM-dd");
            var dt = ChartRepo.GetNhanVienThongKe(tuNgay, denNgay);
            var chart = ChartService.CreateNhanVienChart(dt, "Thống kê nhân viên");
            chart.Dock = DockStyle.Fill;
            var parent = dataGridViewThongKeNhanVien.Parent;
            if (parent != null && parent.Controls.ContainsKey("panelChart"))
            {
                var panelChart = parent.Controls["panelChart"] as Panel;
                if (panelChart != null)
                {
                    panelChart.Controls.Clear();
                    panelChart.Controls.Add(chart);
                }
            }
            else if (parent != null)
            {
                Panel panelChart = new Panel();
                panelChart.Name = "panelChart";
                panelChart.Dock = DockStyle.Bottom;
                panelChart.Height = 350;
                parent.Controls.Add(panelChart);
                panelChart.BringToFront();
                panelChart.Controls.Add(chart);
            }
        }
        private void dataGridViewThongKeNhanVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((dataGridViewThongKeNhanVien.Columns[e.ColumnIndex].Name == "Tổng tiền") && e.Value != null)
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
