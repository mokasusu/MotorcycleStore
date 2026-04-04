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
    public partial class frmKhach_sua : Form
    {
        public frmKhach_sua(String ma, String ten, String diaChi, String sdt)
        {
            InitializeComponent();
            txtMa.Text = ma;
            txtTen.Text = ten;
            txtDiaChi.Text = diaChi;
            txtSDT.Text = sdt;
        }
        SqlFunctions sqlFunctions = new SqlFunctions();
        DBConnection dbConnection = new DBConnection();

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
            String update = "update tblKhachHang set TenKhach = N'" + txtTen.Text + "', DienThoai = N'" + txtSDT.Text + "', DiaChi = N'" + txtDiaChi.Text.Trim() + "' where MaKhach = N'" + txtMa.Text + "'";
            int rowEffect = sqlFunctions.QueryDatabase(update);
            if (rowEffect != 0)
            {
                if (rowEffect != 0)
                {
                    MessageBox.Show("Sửa thông tin nhân viên thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else MessageBox.Show("Sửa thông tin nhân viên thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            Close();
        }

        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
