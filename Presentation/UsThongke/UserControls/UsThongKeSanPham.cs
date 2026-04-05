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
    public partial class UsThongKeSanPham : UserControl
    {
        public UsThongKeSanPham()
        {
            InitializeComponent();
        }
        private void UsThongKeSanPham_Load(object sender, EventArgs e)
        {
            LoadChart();
        }
        private void LoadChart()
        {
            string tuNgay = dtpTuNgay.Value.ToString("yyyy-MM-dd");
            string denNgay = dtpDenNgay.Value.ToString("yyyy-MM-dd");
            var dt = ChartRepo.GetSanPhamThongKe(tuNgay, denNgay);
            var chart = ChartService.CreateSanPhamChart(dt, "Thống kê sản phẩm");
            chart.Dock = DockStyle.Fill;
            var parent = dataGridViewThongKeSanPham.Parent;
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
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        public void tongSoLuongNhap()
        {
            decimal tongTien = 0;

            foreach (DataGridViewRow row in dataGridViewThongKeSanPham.Rows)
            {
                // Kiểm tra dòng không phải là dòng mới (new row)
                if (!row.IsNewRow)
                {
                    object cellValue = row.Cells["Tổng số lượng nhập"].Value;

                    if (cellValue != null && decimal.TryParse(cellValue.ToString(), out decimal giaTri))
                    {
                        tongTien += giaTri;
                    }
                }
            }
            lbnhap.Text = tongTien.ToString();
        }
        public void tongSoLuongBan()
        {
            decimal tongTien = 0;

            foreach (DataGridViewRow row in dataGridViewThongKeSanPham.Rows)
            {
                // Kiểm tra dòng không phải là dòng mới (new row)
                if (!row.IsNewRow)
                {
                    object cellValue = row.Cells["Tổng số lượng bán"].Value;

                    if (cellValue != null && decimal.TryParse(cellValue.ToString(), out decimal giaTri))
                    {
                        tongTien += giaTri;
                    }
                }
            }
            lbban.Text = tongTien.ToString();
        }

    }
}
