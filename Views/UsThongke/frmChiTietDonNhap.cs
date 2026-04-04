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
using Quan_ly_ban_xe_may_2025.Functions;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025.Views.UsThongke
{
    public partial class frmChiTietDonNhap : Form
    {
        String maHDN;
        public frmChiTietDonNhap(String ma)
        {
            InitializeComponent();
            maHDN = ma;
            lbMaDon.Text = maHDN;
        }
        SqlFunctions sqlFunctions = new SqlFunctions();
        DataTable dt = new DataTable();
        public void hienThiLabel()
        {
            String select = "select MaHDN, NgayNhap, nhap.MaNV, TenNV " +
                "from tblHoaDonNhap nhap left join tblNhanVien nv on nhap.MaNV = nv.MaNV " +
                "where MaHDN = '" + maHDN + "'";
            DBConnection dBConnection = new DBConnection();
            SqlCommand cmd = new SqlCommand(select, dBConnection.Connect());
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                lbNgayNhap.Text = Convert.ToDateTime(reader["NgayNhap"]).ToString("dd/MM/yyyy");
                lbMaNV.Text = reader["MaNV"].ToString();
                lbTenNV.Text = reader["TenNV"].ToString();
            }
        }

        private void frmChiTietDonNhap_Load(object sender, EventArgs e)
        {
            hienThiLabel();
            String select = "select MaHDN as 'Mã HDN', nhap.MaHang as 'Mã hàng', " +
                "TenHang as 'Tên hàng', nhap.SoLuong as 'Số lượng', DonGia as 'Đơn giá', " +
                "ThanhTien as 'Thành tiền' " +
                "from tblChiTietHDN nhap join tblDMHang hang on nhap.MaHang = hang.MaHang " +
                "where MaHDN = '" + maHDN + "'";
            sqlFunctions.LoadDataGridView(dt, dataGridView1, select);
            tongTien();
        }
        public void tongTien()
        {
            decimal tongTien = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // Kiểm tra dòng không phải là dòng mới (new row)
                if (!row.IsNewRow)
                {
                    object cellValue = row.Cells["Thành tiền"].Value;

                    if (cellValue != null && decimal.TryParse(cellValue.ToString(), out decimal giaTri))
                    {
                        tongTien += giaTri;
                    }
                }
            }
            CultureInfo culture = new CultureInfo("vi-VN");
            lbTongTien.Text = tongTien.ToString("C0", culture);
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
    }
}
