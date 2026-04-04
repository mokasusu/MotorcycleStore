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
using Microsoft.SqlServer.Server;
using Quan_ly_ban_xe_may_2025.Functions;

namespace Quan_ly_ban_xe_may_2025.Views.UsThongke
{
    public partial class UsThongKeNhanVien : UserControl
    {
        public UsThongKeNhanVien()
        {
            InitializeComponent();
        }
        SqlFunctions sqlFunctions = new SqlFunctions();
        DataTable dt = new DataTable();
        private void UsThongKeNhanVien_Load(object sender, EventArgs e)
        {
            String select = "SELECT nv.manv as 'Mã NV',nv.tennv as 'Tên nhân viên'," +
                "COUNT(hd.MaHDB) AS 'Số đơn bán'," +
                "ISNULL(SUM(hd.tongtien), 0) AS 'Tổng tiền' " +
                "FROM tblNhanVien nv LEFT JOIN tblHoaDonBan hd ON nv.manv = hd.MaNV " +
                "GROUP BY nv.manv, nv.tennv";
            sqlFunctions.LoadDataGridView(dt, dataGridViewThongKeNhanVien, select);

            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.CustomFormat = " ";
            dtpTuNgay.ShowCheckBox = true;
            dtpTuNgay.Checked = false;

            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.CustomFormat = " ";
            dtpDenNgay.ShowCheckBox = true;
            dtpDenNgay.Checked = false;
        }

        public void timKiemTenVaMa()
        {
            String select = "SELECT nv.manv as 'Mã NV',nv.tennv as 'Tên nhân viên'," +
                "COUNT(hd.MaHDB) AS 'Số đơn bán'," +
                "ISNULL(SUM(hd.tongtien), 0) AS 'Tổng tiền' " +
                "FROM tblNhanVien nv LEFT JOIN tblHoaDonBan hd ON nv.manv = hd.MaNV " +
                "where nv.MaNV like N'%" + txtTimKiem.Text.Trim() + "%' or TenNV like N'%" + txtTimKiem.Text.Trim() + "%' " +
                "GROUP BY nv.manv, nv.tennv";
            dt.Clear();
            sqlFunctions.LoadDataGridView(dt, dataGridViewThongKeNhanVien, select);
        }
        public void timkiemTenVaNgay()
        {
            string tuNgay = dtpTuNgay.Value.ToString("yyyy-MM-dd");
            string denNgay = dtpDenNgay.Value.ToString("yyyy-MM-dd");

            String query = "SELECT nv.manv as 'Mã NV',nv.tennv as 'Tên nhân viên'," +
                "COUNT(hd.MaHDB) AS 'Số đơn bán'," +
                "ISNULL(SUM(hd.tongtien), 0) AS 'Tổng tiền' " +
                "FROM tblNhanVien nv LEFT JOIN tblHoaDonBan hd ON nv.MaNV = hd.MaNV " +
                "AND hd.NgayBan BETWEEN '" + tuNgay + "' AND '" + denNgay + "' " +
                "where nv.MaNV like '%" + txtTimKiem.Text.Trim() + "%' or TenNV like '%" + txtTimKiem.Text.Trim() + "%' " +
                "GROUP BY nv.MaNV, nv.TenNV";

            dt.Clear();
            sqlFunctions.LoadDataGridView(dt, dataGridViewThongKeNhanVien, query);
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (dtpDenNgay.Checked && dtpTuNgay.Checked)
            {
                timkiemTenVaNgay();
            }
            else
            {
                timKiemTenVaMa();
            }
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            dtpDenNgay.CustomFormat = dtpDenNgay.Checked ? "dd/MM/yyyy" : " ";
            if (dtpDenNgay.Checked && dtpTuNgay.Checked)
            {
                timkiemTenVaNgay();
            }
            else
            {
                timKiemTenVaMa();
            }
        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            dtpTuNgay.CustomFormat = dtpTuNgay.Checked ? "dd/MM/yyyy" : " ";
            if (dtpDenNgay.Checked && dtpTuNgay.Checked)
            {
                timkiemTenVaNgay();
            }
            else
            {
                timKiemTenVaMa();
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
