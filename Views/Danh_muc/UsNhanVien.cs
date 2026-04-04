using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.FormNCC;
using Quan_ly_ban_xe_may_2025.FormNhanVien;
using Quan_ly_ban_xe_may_2025.Functions;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025
{
    public partial class UsNhanVien : UserControl
    {
        public UsNhanVien()
        {
            InitializeComponent();
        }
        private readonly Application.Services.NhanVienService _nhanVienService = new Application.Services.NhanVienService();
        private BindingList<Domain.Entities.NhanVien> _dsNhanVien = new BindingList<Domain.Entities.NhanVien>();
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void UsNhanVien_Load(object sender, EventArgs e)
        {
            LoadNhanVien();
            cbTieuChiTimKiem.SelectedIndex = 0;
        }

        private void LoadNhanVien()
        {
            _dsNhanVien = new BindingList<Domain.Entities.NhanVien>(_nhanVienService.GetAll());
            dataGridViewNhanVien.DataSource = _dsNhanVien;
        }

        private void btnThemNV_Click(object sender, EventArgs e)
        {
            frmNhanVien_them frmNhanVien_Them = new frmNhanVien_them();
            frmNhanVien_Them.ShowDialog();
            LoadNhanVien();
        }

        private void btnXoaNV_Click(object sender, EventArgs e)
        {
            if (dataGridViewNhanVien.Rows.Count == 0)
            {
                MessageBox.Show("Bảng không có dữ liệu", "Thông báo");
                return;
            }
            DialogResult rs = MessageBox.Show("Bạn có chắc muốn xóa dòng này ?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rs == DialogResult.Yes)
            {
                DataGridViewRow selectedRow = dataGridViewNhanVien.CurrentRow;
                string ma = selectedRow.Cells[0].Value.ToString();
                int result = _nhanVienService.Delete(ma);
                if (result > 0)
                {
                    MessageBox.Show("Xóa thành công", "Thông báo");
                    LoadNhanVien();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại", "Thông báo");
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridViewNhanVien.Rows.Count == 0)
            {
                MessageBox.Show("Bảng không có dữ liệu", "Thông báo");
                return;
            }
            DataGridViewRow selectedRow = dataGridViewNhanVien.CurrentRow;
            string ma = selectedRow.Cells[0].Value.ToString();
            var nv = _nhanVienService.GetById(ma);
            string tenCV = selectedRow.Cells[7].Value.ToString();
            frmNhanVien_sua frmNhanVien_Sua = new frmNhanVien_sua(nv, tenCV);
            frmNhanVien_Sua.ShowDialog();
            LoadNhanVien();
        }
        int tieuChiTimKiem;
        private void cbTieuChiTimKiem_SelectedIndexChanged(object sender, EventArgs e)
        {
            tieuChiTimKiem = cbTieuChiTimKiem.SelectedIndex;
            txtTimKiem.Text = "";
        }
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string[] fields = { "MaNV", "TenNV", "GioiTinh", "NgaySinh", "DienThoai", "DiaChi", "MaCV", "TenCV", "LuongThang" };
            if (tieuChiTimKiem < 0 || tieuChiTimKiem >= fields.Length) return;
            string field = fields[tieuChiTimKiem];
            string keyword = txtTimKiem.Text.Trim();
            var result = _nhanVienService.Search(field, keyword);
            dataGridViewNhanVien.DataSource = new BindingList<Domain.Entities.NhanVien>(result);
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            // Lấy dữ liệu đang hiển thị (đã lọc nếu có)
            var list = _dsNhanVien.ToList();
            var dt = ConvertToDataTable(list);
            SqlFunctions.ExportDataTableToExcel(dt);
        }

        // Helper: Chuyển List<NhanVien> sang DataTable để xuất Excel
        private DataTable ConvertToDataTable(List<Domain.Entities.NhanVien> list)
        {
            var dt = new DataTable();
            dt.Columns.Add("MaNV");
            dt.Columns.Add("TenNV");
            dt.Columns.Add("GioiTinh");
            dt.Columns.Add("NgaySinh", typeof(DateTime));
            dt.Columns.Add("DienThoai");
            dt.Columns.Add("DiaChi");
            dt.Columns.Add("MaCV");
            dt.Columns.Add("LuongThang", typeof(decimal));

            foreach (var nv in list)
            {
                dt.Rows.Add(nv.MaNV, nv.TenNV, nv.GioiTinh, nv.NgaySinh, nv.SDT, nv.DiaChi, nv.MaCV, nv.LuongThang);
            }
            return dt;
        }

        private void dataGridViewNhanVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((dataGridViewNhanVien.Columns[e.ColumnIndex].Name == "Lương tháng") && e.Value != null)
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
