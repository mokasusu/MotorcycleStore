using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.Application.Services;
using Quan_ly_ban_xe_may_2025.Domain.Entities;

namespace Quan_ly_ban_xe_may_2025.Views.UsThongke
{
    public partial class frmChiTietDonNhap : Form
    {
        private readonly string maHDN;
        private readonly HDNService _hdnService = new HDNService();
        private readonly HangService _hangService = new HangService();
        private readonly NhanVienService _nvService = new NhanVienService();

        public frmChiTietDonNhap(string ma)
        {
            InitializeComponent();
            maHDN = ma;
            lbMaDon.Text = maHDN;
        }

        private void hienThiLabel()
        {
            var hdn = _hdnService.GetById(maHDN);
            if (hdn != null)
            {
                lbNgayNhap.Text = hdn.NgayNhap.ToString("dd/MM/yyyy");
                lbMaNV.Text = hdn.MaNV;
                var nv = _nvService.GetById(hdn.MaNV);
                lbTenNV.Text = nv != null ? nv.TenNV : "";
            }
        }

        private void frmChiTietDonNhap_Load(object sender, EventArgs e)
        {
            hienThiLabel();
            LoadChiTietHDN();
        }

        private void LoadChiTietHDN()
        {
            var chiTietList = _hdnService.GetChiTietByHDN(maHDN);
            var hangDict = _hangService.GetAll().ToDictionary(h => h.MaHang, h => h);

            var bindingList = new List<dynamic>();
            foreach (var ct in chiTietList)
            {
                string tenHang = hangDict.ContainsKey(ct.MaHang) ? hangDict[ct.MaHang].TenHang : "";
                bindingList.Add(new
                {
                    MaHDN = ct.MaHDN,
                    MaHang = ct.MaHang,
                    TenHang = tenHang,
                    SoLuong = ct.SoLuong,
                    DonGia = ct.DonGia,
                    ThanhTien = ct.ThanhTien
                });
            }
            dataGridView1.DataSource = bindingList;
            tongTien(chiTietList);
        }

        private void tongTien(List<Domain.Entities.ChiTietHDN> chiTietList)
        {
            decimal tongTien = chiTietList.Sum(ct => ct.ThanhTien);
            CultureInfo culture = new CultureInfo("vi-VN");
            lbTongTien.Text = tongTien.ToString("C0", culture);
        }


        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var colName = dataGridView1.Columns[e.ColumnIndex].DataPropertyName;
            if ((colName == "ThanhTien" || colName == "DonGia") && e.Value != null)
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
