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
using Quan_ly_ban_xe_may_2025.Application.Services;
using Quan_ly_ban_xe_may_2025.Infrastructure.Repositories;

namespace Quan_ly_ban_xe_may_2025.Views.UsThongke
{
    public partial class UsThongKeChiPhi : UserControl
    {
        public UsThongKeChiPhi()
        {
            InitializeComponent();
        }
        private void UsThongKeChiPhi_Load(object sender, EventArgs e)
        {
            LoadChart();
            tinhLuong();
        }
        private void LoadChart()
        {
            var dt = ChartRepo.GetChiPhiTheoThang();
            decimal tongChiPhi = 0;
            foreach (DataRow row in dt.Rows)
            {
                var tongTienObj = row["TongTienThang"];
                if (tongTienObj != null && tongTienObj != DBNull.Value)
                {
                    string tongTienStr = Convert.ToString(tongTienObj) ?? string.Empty;
                    if (!string.IsNullOrEmpty(tongTienStr))
                        tongChiPhi += decimal.Parse(tongTienStr, NumberStyles.AllowThousands, new CultureInfo("vi-VN"));
                }
            }
            var chart = ChartService.CreateChiPhiChart(dt, "Thống kê chi phí nhập hàng " + DateTime.Now.Year);
            label1.Text = "Tổng chi phí nhập : " + tongChiPhi.ToString("N0", new CultureInfo("vi-VN")) + " đ";
            chart.Dock = DockStyle.Fill;
            if (panel1.Controls.Count > 0)
                panel1.Controls.Clear();
            panel1.Controls.Add(chart);
        }
        private void label1_Click(object sender, EventArgs e)
        {
        }
        public void tinhLuong()
        {
            label2.Text = "Tổng lương nhân viên : " + ChartRepo.GetTongLuongNhanVien();
        }
    }
}
