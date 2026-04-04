using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.FormKhach;
using Quan_ly_ban_xe_may_2025.FormNCC;
using Quan_ly_ban_xe_may_2025.Functions;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025
{
    public partial class UsKhachHang : UserControl
    {
        public UsKhachHang()
        {
            InitializeComponent();
        }
        SqlFunctions sqlFunctions = new SqlFunctions();
        DBConnection dbConnection = new DBConnection();
        DataTable dt = new DataTable();
        String select = "select MaKhach as 'Mã khách', TenKhach as 'Tên khách', DienThoai as 'Số điện thoại', DiaChi as 'Địa chỉ' " +
            "from tblKhachHang";

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void UsKhachHang_Load(object sender, EventArgs e)
        {
            sqlFunctions.LoadDataGridView(dt, dataGridViewKhachHang, select);
            cbTieuChiTimKiem.SelectedIndex = 0;
        }
        int tieuChiTimKiem;
        private void cbTieuChiTimKiem_SelectedIndexChanged(object sender, EventArgs e)
        {
            tieuChiTimKiem = cbTieuChiTimKiem.SelectedIndex;
            txtTimKiem.Text = "";
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            String timKiem = "";
            if (tieuChiTimKiem == 0) timKiem = "MaKhach";
            if (tieuChiTimKiem == 1) timKiem = "TenKhach";
            if (tieuChiTimKiem == 2) timKiem = "DiaChi";
            if (tieuChiTimKiem == 3) timKiem = "DienThoai";
            String query = "select MaKhach as 'Mã khách', TenKhach as 'Tên khách', DienThoai as 'Số điện thoại', DiaChi as 'Địa chỉ'" +
                " from tblKhachHang " +
                "where " + timKiem + " like N'%" + txtTimKiem.Text.Trim() + "%'";
            dt.Clear();
            sqlFunctions.LoadDataGridView(dt, dataGridViewKhachHang, query);

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            frmKhach_them frmThem = new frmKhach_them();
            frmThem.ShowDialog();
            dt.Clear();
            sqlFunctions.LoadDataGridView(dt, dataGridViewKhachHang, select);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridViewKhachHang.Rows.Count == 0)
            {
                MessageBox.Show("Bảng không có dữ liệu", "Thông báo");
                return;
            }
            DataGridViewRow selectedRow = dataGridViewKhachHang.CurrentRow;
            String maKH = selectedRow.Cells[0].Value.ToString();

            DialogResult rs = MessageBox.Show("Bạn có muốn khách hàng này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rs == DialogResult.Yes)
            {
                String delete = "delete from tblKhachHang where MaKhach = N'" + maKH + "'";
                sqlFunctions.QueryDatabase(delete);
                dt.Clear();
                sqlFunctions.LoadDataGridView(dt, dataGridViewKhachHang, select);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridViewKhachHang.Rows.Count == 0)
            {
                MessageBox.Show("Bảng không có dữ liệu", "Thông báo");
                return;
            }
            DataGridViewRow selectedRow = dataGridViewKhachHang.CurrentRow;
            String ma = selectedRow.Cells[0].Value.ToString();
            String ten = selectedRow.Cells[1].Value.ToString();
            String diaChi = selectedRow.Cells[2].Value.ToString();
            String sdt = selectedRow.Cells[3].Value.ToString();
            frmKhach_sua frmSuaKH = new frmKhach_sua(ma, ten, diaChi, sdt);
            frmSuaKH.ShowDialog();
            dt.Clear();
            sqlFunctions.LoadDataGridView(dt, dataGridViewKhachHang, select);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            dt = SqlFunctions.GetDataToTable(select);

            SqlFunctions.ExportDataTableToExcel(dt);
        }
    }
}
