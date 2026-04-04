using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.Functions;

namespace Quan_ly_ban_xe_may_2025.Views
{
    public partial class frmDMK : Form
    {
        public frmDMK()
        {
            InitializeComponent();
        }

        string select = "SELECT MatKhau FROM tblTaikhoan";
        SqlFunctions sqlFunctions = new SqlFunctions();

        private void frmDMK_Load(object sender, EventArgs e)
        {
            label5.Visible = false;
            label6.Visible = false;
            label7.Visible = false;
        }

        private void btnDMK_Click(object sender, EventArgs e)
        {
            CheckMK();
            if(label5.Visible == true)
            {
                txtMKCu.Focus();
                return;
            }
            if (label6.Visible == true)
            {
                txtMKCu.Focus();
                return;
            }
            if(label7.Visible == true)
            {
                txtMKMoi2.Focus();
                return;
            }
            string mkmoi = txtMKMoi1.Text.Trim();
            string update = $"UPDATE tblTaikhoan SET MatKhau = '{mkmoi}'";
            sqlFunctions.QueryDatabase(update);
            MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void CheckMK()
        {
            DataTable dt = new DataTable();
            dt = SqlFunctions.GetDataToTable(select);
            string mkcu = dt.Rows[0]["MatKhau"].ToString();
            string mkcu_nhap = txtMKCu.Text.Trim();
            string mkmoi1 = txtMKMoi1.Text.Trim();
            string mkmoi2 = txtMKMoi2.Text.Trim();
            if (mkcu != mkcu_nhap)
            {
                label5.Visible = true;
                label5.Text = "mật khẩu không đúng";
            }
            else
            {
                label5.Visible = false;

            }
            if (string.IsNullOrWhiteSpace(mkmoi1))
            {
                label6.Visible = true;
                label6.Text = "Vui lòng nhập mật khẩu mới!";
            }
            else
            {
                label6.Visible = false;
            }
            if (mkmoi1 != mkmoi2)
            {
                label7.Visible = true;
                label7.Text = "mật khẩu không khớp!";
            }
            else
            {
                label7.Visible = false;
            }
        }
    }
}
