using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.Application.Services;

namespace Quan_ly_ban_xe_may_2025.Views.UsThongke
{
    public partial class frmChiTietDonBan : Form
    {
        private readonly string maHDB;
        private readonly HDBService _hdbService = new HDBService();
        private readonly NhanVienService _nhanVienService = new NhanVienService();
        private readonly ChiTietHDBService _chiTietHDBService = new ChiTietHDBService();
        private readonly HangService _hangService = new HangService();

        public frmChiTietDonBan(string ma)
        {
            InitializeComponent();
            maHDB = ma;
            lbMaDon.Text = maHDB;
        }

        public void hienThiLabel()
        {
            var hdb = _hdbService.GetById(maHDB);
            if (hdb != null)
            {
                lbNgayNhap.Text = hdb.NgayMua.ToString("dd/MM/yyyy");
                lbMaNV.Text = hdb.MaNV;
                var nv = _nhanVienService.GetById(hdb.MaNV);
                lbTenNV.Text = nv != null ? nv.TenNV : "";
            }
        }

        private void frmChiTietDonBan_Load(object sender, EventArgs e)
        {
            var chiTietList = _chiTietHDBService.GetByMaHDB(maHDB);
            var hangList = _hangService.GetAll();
            var data = chiTietList.Select(ct => new
            {
                MaHDB = ct.MaDDH,
                MaHang = ct.MaHang,
                TenHang = hangList.FirstOrDefault(h => h.MaHang == ct.MaHang)?.TenHang ?? ct.MaHang,
                SoLuong = ct.SoLuong,
                DonGiaBan = ct.DonGiaBan,
                ThanhTien = ct.ThanhTien
            }).ToList();
            dataGridView1.DataSource = data;
            hienThiLabel();
            tongTien();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((dataGridView1.Columns[e.ColumnIndex].Name == "Thành tiền" || dataGridView1.Columns[e.ColumnIndex].Name == "Đơn giá") && e.Value != null)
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
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    object cellValue = row.Cells["ThanhTien"].Value;
                    if (cellValue != null && decimal.TryParse(cellValue.ToString(), out decimal giaTri))
                    {
                        tongTien += giaTri;
                    }
                }
            }
            CultureInfo culture = new CultureInfo("vi-VN");
            lbTongTien.Text = tongTien.ToString("C0", culture);
        }
    }
}
