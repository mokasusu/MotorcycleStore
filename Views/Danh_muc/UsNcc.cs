using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.FormNCC;
using Quan_ly_ban_xe_may_2025.Application.Services;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Quan_ly_ban_xe_may_2025
{
    public partial class UsNcc : UserControl
    {
        public UsNcc()
        {
            InitializeComponent();
        }
        private readonly NCCService _nccService = new NCCService();
        private List<NCC> _nccList = new List<NCC>();

        private void UsNcc_Load(object sender, EventArgs e)
        {
            cbbTimKiem.SelectedIndex = 0;
            LoadNCC();

        private void LoadNCC()
        {
            _nccList = _nccService.GetAll();
            dataGridViewNCC.DataSource = null;
            dataGridViewNCC.DataSource = _nccList;
        }
        }
        private void btnThem_Click_1(object sender, EventArgs e)
        {
            frmNCC_them frmThemNCC = new frmNCC_them();
            frmThemNCC.ShowDialog();
            LoadNCC();
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (dataGridViewNCC.Rows.Count == 0)
            {
                MessageBox.Show("Bảng không có dữ liệu", "Thông báo");
                return;
            }
            DataGridViewRow selectedRow = dataGridViewNCC.CurrentRow;
            string ma = selectedRow.Cells[0].Value.ToString();
            string error;
            if (_nccService.Delete(ma, out error))
            {
                MessageBox.Show("Xóa nhà cung cấp thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(error ?? "Xóa nhà cung cấp thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            LoadNCC();

        }
        int tieuChiTimKiem;
        private void cbbTimKiem_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            tieuChiTimKiem = cbbTimKiem.SelectedIndex;
            txtTimKiem.Text = "";
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string search = txtTimKiem.Text.Trim().ToLower();
            List<NCC> filtered = _nccList;
            switch (tieuChiTimKiem)
            {
                case 0: // MaNCC
                    filtered = _nccList.Where(n => n.MaNCC != null && n.MaNCC.ToLower().Contains(search)).ToList();
                    break;
                case 1: // TenNCC
                    filtered = _nccList.Where(n => n.TenNCC != null && n.TenNCC.ToLower().Contains(search)).ToList();
                    break;
                case 2: // DiaChi
                    filtered = _nccList.Where(n => n.DiaChi != null && n.DiaChi.ToLower().Contains(search)).ToList();
                    break;
                case 3: // SDT
                    filtered = _nccList.Where(n => n.SDT != null && n.SDT.ToLower().Contains(search)).ToList();
                    break;
                default:
                    break;
            }
            dataGridViewNCC.DataSource = null;
            dataGridViewNCC.DataSource = filtered;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridViewNCC.Rows.Count == 0)
            {
                MessageBox.Show("Bảng không có dữ liệu", "Thông báo");
                return;
            }
            DataGridViewRow selectedRow = dataGridViewNCC.CurrentRow;
            string ma = selectedRow.Cells[0].Value.ToString();
            string ten = selectedRow.Cells[1].Value.ToString();
            string diaChi = selectedRow.Cells[2].Value.ToString();
            string sdt = selectedRow.Cells[3].Value.ToString();
            frmNCC_sua frmSuaNCC = new frmNCC_sua(ma, ten, diaChi, sdt);
            frmSuaNCC.ShowDialog();
            LoadNCC();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Xuất excel từ danh sách NCC hiện tại
            // Nếu có ExcelHelper thì dùng, nếu không thì bỏ qua hoặc tự cài đặt
            MessageBox.Show("Chức năng xuất Excel cần bổ sung Helper riêng!", "Thông báo");
        }
    }
}
