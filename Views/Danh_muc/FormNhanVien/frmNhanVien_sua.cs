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
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Functions;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025.FormNhanVien
{
    public partial class frmNhanVien_sua : Form
    {
        public frmNhanVien_sua(NhanVien nv, String tenCV)
        {
            InitializeComponent();
            txtMaNV.Text = nv.MaNV;
            txtTenNV.Text = nv.TenNV;
            txtDiaChi.Text = nv.DiaChi;
            txtDienThoai.Text = nv.SDT;
            cbGioiTinh.Text = nv.GioiTinh;
            dateTimePicker.Text = nv.NgaySinh.ToString();
            txtLuong.Text = nv.LuongThang.ToString();
            txtTenCV.Text = tenCV;
            DataTable tblCV = new DataTable();
            String selectTblCongViec = "select * from tblCongViec";
            sqlFunctions.loadComboBox(tblCV, cbMaCV, selectTblCongViec, "MaCV", "MaCV");
            cbMaCV.SelectedIndex = Convert.ToInt32(nv.MaCV) - 1;

        }
        DBConnection dbConnection = new DBConnection();
        SqlFunctions sqlFunctions = new SqlFunctions();


        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Text == "")
            {
                MessageBox.Show("Vui lòng nhập họ tên nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaNV.Focus();
                return;
            }
            if (txtDienThoai.Text == "")
            {
                MessageBox.Show("Vui lòng nhập số điện thoại cho nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDienThoai.Focus();
                return;
            }
            String sdt = txtDienThoai.Text;
            if (!ValidHelper.IsValidPhone(sdt))
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số điện thoại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDienThoai.Focus();
                return;
            }
            if (txtDiaChi.Text == "")
            {
                MessageBox.Show("Vui lòng nhập địa chỉ cho nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDiaChi.Focus();
                return;
            }

            String update = "update tblNhanVien set TenNV = N'" + txtTenNV.Text + "', GioiTinh = " + cbGioiTinh.SelectedIndex + "" +
                ", DienThoai = N'" + txtDienThoai.Text + "', DiaChi = N'" + txtDiaChi.Text + "', NgaySinh = N'" + dateTimePicker.Value.ToString() + "' " +
                ", MaCV = N'" + cbMaCV.Text + "' where MaNV = N'" + txtMaNV.Text + "'";
            int rowEffect = sqlFunctions.QueryDatabase(update);
            if (rowEffect != 0)
            {
                MessageBox.Show("Sửa thông tin nhân viên thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else MessageBox.Show("Sửa thông tin nhân viên thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        private void cbMaCV_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView drv = cbMaCV.SelectedItem as DataRowView;
            txtTenCV.Text = drv["TenCV"].ToString();
            txtLuong.Text = drv["LuongThang"].ToString();
        }

        private void frmNhanVien_sua_Load(object sender, EventArgs e)
        {
            txtMaNV.Enabled = false;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
