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

namespace Quan_ly_ban_xe_may_2025.FormKhach
{
    public partial class frmKhach_them : Form
    {
        public frmKhach_them()
        {
            InitializeComponent();
        }
        SqlFunctions sqlFunctions = new SqlFunctions();
        String query = "SELECT Count(*) FROM tblKhachHang";

        public void khoiTaoIDKH()
        {
            string max = "select max(right(MaKhach, LEN(MaKhach) - 2)) from tblKhachHang";
            SqlConnection conn = new DBConnection().Connect();
            SqlCommand cmd = new SqlCommand(max, conn);
            object result = cmd.ExecuteScalar();
            int stt = Convert.ToInt32(result) + 1;
            txtMa.Text = "KH" + stt.ToString();
            DBConnection.Disconnect();
        }
        private void frmKhach_them_Load(object sender, EventArgs e)
        {
            khoiTaoIDKH();
        }
        public void resetTextBox()
        {
            txtTen.Text = "";
            txtDiaChi.Text = "";
            txtSDT.Text = "";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!ValidHelper.IsNotEmpty(txtTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ dữ liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTen.Focus();
                return;
            }
            if (!ValidHelper.IsNotEmpty(txtDiaChi))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ dữ liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDiaChi.Focus();
                return;
            }
            if (!ValidHelper.IsNotEmpty(txtSDT))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ dữ liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSDT.Focus();
                return;
            }
            String sdt = txtSDT.Text;
            if (!ValidHelper.IsValidPhone(sdt))
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số điện thoại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSDT.Focus();
                return;
            }
            String insert = "insert into tblKhachHang(MaKhach, TenKhach, DiaChi, DienThoai) " +
                " values(N'" + txtMa.Text + "', N'" + txtTen.Text + "', N'" + txtDiaChi.Text + "', " +
                " N'" + txtSDT.Text + "' )";
            int rowEffect = sqlFunctions.QueryDatabase(insert);
            if (rowEffect != 0)
            {
                MessageBox.Show("Thêm nhân viên thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else MessageBox.Show("Thêm nhân viên Thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            khoiTaoIDKH();
            resetTextBox();
            txtTen.Focus();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
