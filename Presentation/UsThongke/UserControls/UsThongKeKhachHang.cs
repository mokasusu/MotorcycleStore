using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.Application.Services;

namespace Quan_ly_ban_xe_may_2025.Views.UsThongke
{
    public partial class UsThongKeKhachHang : UserControl
    {
        private readonly KhachHangService _khService = new KhachHangService();
        private readonly HDBService _hdbService = new HDBService();

        private DataGridView dgvKhach;
        private Label lblTongKhach;
        private Label lblTongHoaDon;
        private Label lblTongTien;

        public UsThongKeKhachHang()
        {
            InitializeComponent();
            InitCustomControls();
            LoadThongKe();
        }

        private void InitCustomControls()
        {
            dgvKhach = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 400,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            Controls.Add(dgvKhach);

            lblTongKhach = new Label { Left = 10, Top = 410, Width = 400, Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold) };
            lblTongHoaDon = new Label { Left = 10, Top = 440, Width = 400, Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold) };
            lblTongTien = new Label { Left = 10, Top = 470, Width = 400, Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold) };
            Controls.Add(lblTongKhach);
            Controls.Add(lblTongHoaDon);
            Controls.Add(lblTongTien);
        }

        private void LoadThongKe()
        {
            var khachList = _khService.GetAll();
            var hdbList = _hdbService.GetAll();

            // Thống kê từng khách hàng: số hóa đơn, tổng tiền
            var thongKe = khachList.Select(kh => new
            {
                MaKH = kh.MaKH,
                Ten = kh.Ten,
                DiaChi = kh.DiaChi,
                SDT = kh.SDT,
                SoHoaDon = hdbList.Count(hdb => hdb.MaKH == kh.MaKH),
                TongTien = hdbList.Where(hdb => hdb.MaKH == kh.MaKH).Sum(hdb => hdb.TongTien)
            }).ToList();

            dgvKhach.DataSource = thongKe;

            lblTongKhach.Text = $"Tổng số khách hàng: {khachList.Count}";
            lblTongHoaDon.Text = $"Tổng số hóa đơn: {hdbList.Count}";
            lblTongTien.Text = $"Tổng tiền đã bán: {hdbList.Sum(hdb => hdb.TongTien):C0}";
        }
    }
}
