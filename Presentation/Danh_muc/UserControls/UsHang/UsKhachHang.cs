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
// using Quan_ly_ban_xe_may_2025.Functions;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025
{
    public partial class UsKhachHang : UserControl
    {
        public UsKhachHang()
        {
            InitializeComponent();
        }
        private readonly Application.Services.KhachHangService _khachHangService = new Application.Services.KhachHangService();
        private List<Domain.Entities.KhachHang> dsKhach = new List<Domain.Entities.KhachHang>();

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void UsKhachHang_Load(object sender, EventArgs e)
        {
            LoadKhachHang();
            cbTieuChiTimKiem.SelectedIndex = 0;
        }

        private void LoadKhachHang()
        {
            dsKhach = _khachHangService.GetAll();
            dataGridViewKhachHang.Rows.Clear();
            foreach (var kh in dsKhach)
            {
                dataGridViewKhachHang.Rows.Add(kh.MaKH, kh.Ten, kh.SDT, kh.DiaChi);
            }
        }
        int tieuChiTimKiem;
        private void cbTieuChiTimKiem_SelectedIndexChanged(object sender, EventArgs e)
        {
            tieuChiTimKiem = cbTieuChiTimKiem.SelectedIndex;
            txtTimKiem.Text = "";
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string[] fields = { "MaKH", "Ten", "DiaChi", "SDT" };
            string field = fields[tieuChiTimKiem];
            string keyword = txtTimKiem.Text.Trim();
            var result = _khachHangService.Search(field, keyword);
            dataGridViewKhachHang.Rows.Clear();
            foreach (var kh in result)
            {
                dataGridViewKhachHang.Rows.Add(kh.MaKH, kh.Ten, kh.SDT, kh.DiaChi);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var frmThem = new FormKhach.frmKhach_them();
            frmThem.ShowDialog();
            LoadKhachHang();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridViewKhachHang.Rows.Count == 0)
            {
                MessageBox.Show("Bảng không có dữ liệu", "Thông báo");
                return;
            }
            var selectedRow = dataGridViewKhachHang.CurrentRow;
            if (selectedRow == null || selectedRow.Cells[0].Value == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng để xoá", "Thông báo");
                return;
            }
            string maKH = selectedRow.Cells[0].Value?.ToString() ?? string.Empty;
            DialogResult rs = MessageBox.Show("Bạn có muốn xoá khách hàng này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rs == DialogResult.Yes)
            {
                int result = !string.IsNullOrEmpty(maKH) ? _khachHangService.Delete(maKH) : 0;
                if (result > 0)
                {
                    MessageBox.Show("Xoá khách hàng thành công", "Thông báo");
                    LoadKhachHang();
                }
                else
                {
                    MessageBox.Show("Xoá khách hàng thất bại", "Thông báo");
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridViewKhachHang.Rows.Count == 0)
            {
                MessageBox.Show("Bảng không có dữ liệu", "Thông báo");
                return;
            }
            var selectedRow = dataGridViewKhachHang.CurrentRow;
            if (selectedRow == null || selectedRow.Cells[0].Value == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng để sửa", "Thông báo");
                return;
            }
            string ma = selectedRow.Cells[0].Value?.ToString() ?? string.Empty;
            string ten = selectedRow.Cells[1].Value?.ToString() ?? string.Empty;
            string sdt = selectedRow.Cells[2].Value?.ToString() ?? string.Empty;
            string diaChi = selectedRow.Cells[3].Value?.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Dữ liệu khách hàng không hợp lệ.", "Thông báo");
                return;
            }
            var frmSuaKH = new FormKhach.frmKhach_sua(ma, ten, diaChi, sdt);
            frmSuaKH.ShowDialog();
            LoadKhachHang();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var dt = ToDataTable(dsKhach);
            Application.Helpers.ExcelHelper.ExportDataTableToExcel(dt, "Danh sách khách hàng");
        }

        // Helper chuyển List<KhachHang> sang DataTable
        private DataTable ToDataTable(List<Domain.Entities.KhachHang> list)
        {
            var dt = new DataTable();
            dt.Columns.Add("Mã khách");
            dt.Columns.Add("Tên khách");
            dt.Columns.Add("Số điện thoại");
            dt.Columns.Add("Địa chỉ");
            foreach (var kh in list)
            {
                dt.Rows.Add(kh.MaKH, kh.Ten, kh.SDT, kh.DiaChi);
            }
            return dt;
        }
    }
}
