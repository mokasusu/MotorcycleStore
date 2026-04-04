using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.Entities;
using Quan_ly_ban_xe_may_2025.Functions;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace Quan_ly_ban_xe_may_2025.Views.UsThongke
{
    public partial class UsThongKeSanPham : UserControl
    {
        public UsThongKeSanPham()
        {
            InitializeComponent();
        }
        SqlFunctions sqlFunctions = new SqlFunctions();
        DataTable dt = new DataTable();
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void UsThongKeSanPham_Load(object sender, EventArgs e)
        {
            timKiemTheoTen();
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.CustomFormat = " ";
            dtpTuNgay.ShowCheckBox = true;
            dtpTuNgay.Checked = false;

            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.CustomFormat = " ";
            dtpDenNgay.ShowCheckBox = true;
            dtpDenNgay.Checked = false;

        }

        public void timKiemTheoTenVaNgay()
        {
            string tuKhoa = txtTimKiem.Text.Replace("'", "''"); // Escape dấu nháy đơn
            string tuNgay = dtpTuNgay.Value.ToString("yyyy-MM-dd");
            string denNgay = dtpDenNgay.Value.ToString("yyyy-MM-dd");

            string query = @$"SELECT hh.MaHang as 'Mã hàng', hh.TenHang as 'Tên hàng',
                            ISNULL(nhap.TongSoLuongNhap, 0) AS 'Tổng số lượng nhập',
                            ISNULL(ban.TongSoLuongBan, 0) AS 'Tổng số lượng bán'
                            FROM tblDMHang hh 
                            LEFT JOIN (SELECT ctn.MaHang, SUM(ctn.SoLuong) AS TongSoLuongNhap
                                FROM tblChiTietHDN ctn INNER JOIN tblHoaDonNhap pn ON ctn.MaHDN = pn.MaHDN
                                WHERE pn.NgayNhap BETWEEN '{tuNgay}' AND '{denNgay}'
                                GROUP BY ctn.MaHang) AS nhap ON hh.MaHang = nhap.MaHang 
                            LEFT JOIN (SELECT ctb.MaHang, SUM(ctb.SoLuong) AS TongSoLuongBan
                            FROM tblChiTietHDB ctb INNER JOIN tblHoaDonBan pb ON ctb.MaHDB = pb.MaHDB
                                WHERE pb.NgayBan BETWEEN '{tuNgay}' AND '{denNgay}'
                                GROUP BY ctb.MaHang) AS ban ON hh.MaHang = ban.MaHang
                            WHERE hh.MaHang LIKE N'%{tuKhoa}%' OR hh.TenHang LIKE N'%{tuKhoa}%'
                            ORDER BY hh.MaHang;";
            dt.Clear();
            sqlFunctions.LoadDataGridView(dt, dataGridViewThongKeSanPham, query);
            tongSoLuongBan();
            tongSoLuongNhap();
        }

        public void timKiemTheoTen()
        {
            string tuKhoa = txtTimKiem.Text.Replace("'", "''"); // Escape dấu nháy đơn
            String timkiem = @$"SELECT hh.MaHang as 'Mã hàng', hh.TenHang as 'Tên hàng',
                                ISNULL(nhap.TongSoLuongNhap, 0) AS 'Tổng số lượng nhập',
                                ISNULL(ban.TongSoLuongBan, 0) AS 'Tổng số lượng bán'
                                FROM tblDMHang hh LEFT JOIN( SELECT ctn.MaHang, SUM(ctn.SoLuong) AS TongSoLuongNhap
                                    FROM tblChiTietHDN ctn GROUP BY ctn.MaHang ) AS nhap ON hh.MaHang = nhap.MaHang
                                LEFT JOIN( SELECT ctb.MaHang, SUM(ctb.SoLuong) AS TongSoLuongBan FROM tblChiTietHDB ctb
                                    GROUP BY ctb.MaHang) AS ban ON hh.MaHang = ban.MaHang
                                WHERE hh.MaHang LIKE N'%{tuKhoa}%' OR hh.TenHang LIKE N'%{tuKhoa}%' ORDER BY hh.MaHang; ";
            dt.Clear();
            sqlFunctions.LoadDataGridView(dt, dataGridViewThongKeSanPham, timkiem);
            tongSoLuongBan();
            tongSoLuongNhap();
        }
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (dtpDenNgay.Checked && dtpTuNgay.Checked)
            {
                timKiemTheoTenVaNgay();
            }
            else
            {
                timKiemTheoTen();
            }
        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            dtpTuNgay.CustomFormat = dtpTuNgay.Checked ? "dd/MM/yyyy" : " ";

            if (dtpDenNgay.Checked && dtpTuNgay.Checked)
            {
                timKiemTheoTenVaNgay();
            }
            else
            {
                timKiemTheoTen();
            }
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            dtpDenNgay.CustomFormat = dtpDenNgay.Checked ? "dd/MM/yyyy" : " ";

            if (dtpDenNgay.Checked && dtpTuNgay.Checked)
            {
                timKiemTheoTenVaNgay();
            }
            else
            {
                timKiemTheoTen();
            }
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
