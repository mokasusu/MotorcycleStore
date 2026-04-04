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
    public partial class frmChiTietDonBan : Form
    {
        String maHDB;
        public frmChiTietDonBan(String ma)
        {
            InitializeComponent();
            maHDB = ma;
            lbMaDon.Text = maHDB;
        }
        SqlFunctions sqlFunctions = new SqlFunctions();
        DataTable dt = new DataTable();
        public void hienThiLabel()
        {
            String select = "select MaHDB, NgayBan, ban.MaNV, TenNV " +
                "from tblHoaDonBan ban left join tblNhanVien nv on ban.MaNV = nv.MaNV " +
                "where MaHDB = '" + maHDB + "'";
            DBConnection dBConnection = new DBConnection();
            SqlCommand cmd = new SqlCommand(select, dBConnection.Connect());
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                lbNgayNhap.Text = Convert.ToDateTime(reader["NgayBan"]).ToString("dd/MM/yyyy");
                lbMaNV.Text = reader["MaNV"].ToString();
                lbTenNV.Text = reader["TenNV"].ToString();
            }
        }

        private void frmChiTietDonBan_Load(object sender, EventArgs e)
        {
            String select = "select MaHDB as 'Mã HDB', ban.MaHang as 'Mã hàng', " +
                "TenHang as 'Tên hàng', ban.SoLuong as 'Số lượng', ban.DonGiaBan as 'Đơn giá', " +
                "ThanhTien as 'Thành tiền' " +
                "from tblChiTietHDB ban join tblDMHang hang on ban.MaHang = hang.MaHang " +
                "where MaHDB = '" + maHDB + "'";
            sqlFunctions.LoadDataGridView(dt, dataGridView1, select);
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
    }
}
