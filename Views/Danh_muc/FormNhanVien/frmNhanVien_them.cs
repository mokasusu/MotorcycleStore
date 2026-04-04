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
using Quan_ly_ban_xe_may_2025.Functions;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Quan_ly_ban_xe_may_2025.FormNhanVien
{
    public partial class frmNhanVien_them : Form
    {
        public frmNhanVien_them()
        {
            InitializeComponent();
        }
        SqlFunctions sqlFunctions = new SqlFunctions();


        public void resetTextBox()
        {
            txtTenNV.Text = "";
            txtDiaChi.Text = "";
            txtDienThoai.Text = "";
            cbGioiTinh.SelectedIndex = 0;
            cbMaCV.SelectedIndex = 0;

        }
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

            String insert = "insert into tblNhanVien(MaNV, TenNV, GioiTinh, NgaySinh, DienThoai, DiaChi, MaCV) " +
                " values(N'" + txtMaNV.Text + "', N'" + txtTenNV.Text.Trim() + "', " + cbGioiTinh.SelectedIndex + ", " +
                " N'" + dateTimePicker.Value.ToString() + "', N'" + txtDienThoai.Text + "', N'" + txtDiaChi.Text + "', N'" + cbMaCV.Text + "' )";
            int rowEffect = sqlFunctions.QueryDatabase(insert);
            if (rowEffect != 0)
            {
                MessageBox.Show("Thêm nhân viên thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else MessageBox.Show("Thêm nhân viên thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            khoiTaoIDNV();
            resetTextBox();
            txtMaNV.Focus();
        }

        public void khoiTaoIDNV()
        {
            string max = "select max(right(MaNV, LEN(MaNV) - 2)) from tblNhanVien";
            SqlConnection conn = new DBConnection().Connect();
            SqlCommand cmd = new SqlCommand(max, conn);
            object result = cmd.ExecuteScalar();
            int stt = Convert.ToInt32(result) + 1;
            txtMaNV.Text = "NV" + stt.ToString();
            DBConnection.Disconnect();
        }

        private void frmNhanVien_them_Load(object sender, EventArgs e)
        {
            DataTable tblCV = new DataTable();
            String selectTblCongViec = "select * from tblCongViec";
            khoiTaoIDNV();
            cbGioiTinh.SelectedIndex = 0;
            sqlFunctions.loadComboBox(tblCV, cbMaCV, selectTblCongViec, "MaCV", "MaCV");
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cbMaCV_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView drv = cbMaCV.SelectedItem as DataRowView;
            txtTenCV.Text = drv["TenCV"].ToString();
            txtLuong.Text = drv["LuongThang"].ToString();
        }

        private void txtDienThoai_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDienThoai_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                // Ngăn không cho ký tự đó được nhập
                e.Handled = true;
            }
        }
    }
}
