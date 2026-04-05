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
    public partial class UsThongKeHoaDon : UserControl
    {
        public UsThongKeHoaDon()
        {
            InitializeComponent();
        }

        private void UsThongKeHoaDon_Load(object sender, EventArgs e)
        {
            LoadChart();
        }

        private void LoadChart()
        {
            string tuNgay = dtpTu.Value.ToString("yyyy-MM-dd");
            string denNgay = dtpDen.Value.ToString("yyyy-MM-dd");
            string type = cbTimKiem.SelectedIndex == 0 ? "Nhap" : "Ban";
            var dt = ChartRepo.GetHoaDonThongKe(tuNgay, denNgay, type);
            var chart = ChartService.CreateHoaDonChart(dt, "Thống kê hóa đơn");
            chart.Dock = DockStyle.Fill;
            var parent = dataGridViewThongKeHoaDon.Parent;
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

        // Đã loại bỏ các hàm chi tiết cũ, chỉ còn chart

        private void dataGridViewThongKeSanPham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cbTimKiem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTimKiem.SelectedIndex == 0)
            {
            }
            else
            {
            }
        }

        private void txtGiaTu_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtGiaDen_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        public bool checkNgay()
        {
            if (dtpTu.Checked && dtpDen.Checked) return true;
            return false;
        }
        public bool checkGia()
        {
            if (txtGiaTu.Text != "" && txtGiaDen.Text != "") return true;
            return false;
        }

        public bool checkNgayVaGia()
        {
            if (checkNgay() && checkGia()) return true;
            return false;
        }

        private void dataGridViewThongKeHoaDon_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((dataGridViewThongKeHoaDon.Columns[e.ColumnIndex].Name == "Tổng tiền") && e.Value != null)
            {
                if (decimal.TryParse(e.Value.ToString(), out decimal value))
                {
                    CultureInfo culture = new CultureInfo("vi-VN");
                    e.Value = value.ToString("C0", culture);
                    e.FormattingApplied = true;
                }
            }
        }
        public void tongTien()
        {
            decimal tongTien = 0;

            foreach (DataGridViewRow row in dataGridViewThongKeHoaDon.Rows)
            {
                // Kiểm tra dòng không phải là dòng mới (new row)
                if (!row.IsNewRow)
                {
                    object cellValue = row.Cells["Tổng tiền"].Value;

                    if (cellValue != null && decimal.TryParse(cellValue.ToString(), out decimal giaTri))
                    {
                        tongTien += giaTri;
                    }
                }
            }
            CultureInfo culture = new CultureInfo("vi-VN");
            lbTien.Text = tongTien.ToString("C0", culture);
        }
        public void soLuongDon()
        {
            decimal dem = 0;

            foreach (DataGridViewRow row in dataGridViewThongKeHoaDon.Rows)
            {
                // Kiểm tra dòng không phải là dòng mới (new row)
                if (!row.IsNewRow)
                {
                    dem++;
                }
            }
            lbSoDon.Text = dem.ToString();
        }
    }
}
