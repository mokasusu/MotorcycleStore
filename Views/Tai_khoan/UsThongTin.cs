using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.Functions;

namespace Quan_ly_ban_xe_may_2025.Views
{
    public partial class UsThongTin : UserControl
    {
        public UsThongTin()
        {
            InitializeComponent();
        }

        string select = "SELECT TenTaiKhoan, MatKhau, HoTen, NgaySinh, GioiTinh, QueQuan, Email, SDT  FROM tblTaikhoan";
        SqlFunctions sqlFunctions = new SqlFunctions();
        private void UsThongTin_Load(object sender, EventArgs e)
        {
            cbGioiTinh.DisplayMember = "Text";
            cbGioiTinh.ValueMember = "Value";
            cbGioiTinh.DataSource = new[]
            {
                new { Value = false, Text = "Nam" },
                new { Value = true, Text = "Nữ" }
            }.ToList();

            Load_TT();
        }


        private void Load_TT()
        {
            DataTable dt = SqlFunctions.GetDataToTable(select);
            if (dt.Rows.Count > 0)
            {
                txtHoTen.Text = dt.Rows[0]["HoTen"].ToString();
                dtpNgaySinh.Value = Convert.ToDateTime(dt.Rows[0]["NgaySinh"]);
                cbGioiTinh.SelectedValue = Convert.ToBoolean(dt.Rows[0]["GioiTinh"]);
                txtQueQuan.Text = dt.Rows[0]["QueQuan"].ToString();
                txtEmail.Text = dt.Rows[0]["Email"].ToString();
                mskSDT.Text = dt.Rows[0]["SDT"].ToString();

                // Trạng thái các textbox
                txtHoTen.ReadOnly = true;
                dtpNgaySinh.Enabled = false;
                cbGioiTinh.Enabled = false;
                txtQueQuan.ReadOnly = true;
                txtEmail.ReadOnly = true;
                mskSDT.ReadOnly = true;
                btnHuy.Visible = false;
                btnLuu.Visible = false;
            }
        }

        private void btnThayDoi_Click(object sender, EventArgs e)
        {
            txtHoTen.ReadOnly = false;
            dtpNgaySinh.Enabled = true;
            txtQueQuan.ReadOnly = false;
            txtEmail.ReadOnly = false;
            cbGioiTinh.Enabled = true;
            mskSDT.ReadOnly = false;
            btnThayDoi.Visible = false;
            linkLabelDMK.Visible = false;
            btnHuy.Visible = true;
            btnLuu.Visible = true;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            txtHoTen.ReadOnly = true;
            dtpNgaySinh.Enabled = false;
            cbGioiTinh.Enabled = false;
            txtQueQuan.ReadOnly = true;
            txtEmail.ReadOnly = true;
            mskSDT.ReadOnly = true;
            btnThayDoi.Visible = true;
            linkLabelDMK.Visible = true;
            btnHuy.Visible = false;
            btnLuu.Visible = false;
            Load_TT();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text;
            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập họ và tên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }
            string queQuan = txtQueQuan.Text;
            if (string.IsNullOrWhiteSpace(queQuan))
            {
                MessageBox.Show("Vui lòng nhập quê quán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQueQuan.Focus();
                return;
            }
            string email = txtEmail.Text;
            string pattern = @"^[a-zA-Z0-9._%+-]+@gmail\.com$";

            if (!Regex.IsMatch(email, pattern))
            {
                MessageBox.Show("Vui lòng nhập đúng địa chỉ Email", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DateTime ngaySinh = dtpNgaySinh.Value;
            if (ngaySinh > DateTime.Now)
            {
                MessageBox.Show("Vui lòng nhập đúng ngày sinh!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpNgaySinh.Focus();
                return;
            }
            bool gioiTinh = Convert.ToBoolean(cbGioiTinh.SelectedValue);
            string sdt = new string(mskSDT.Text.Where(char.IsDigit).ToArray());

            if (sdt.Length != 10 || !sdt.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại phải gồm đúng 10 chữ số.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mskSDT.Focus();
                return;
            }

            // Cập nhật thông tin vào cơ sở dữ liệu
            string update = $@"UPDATE tblTaikhoan 
                    SET HoTen = N'{hoTen}', 
                        NgaySinh = '{ngaySinh:yyyy-MM-dd}', 
                        GioiTinh = {(gioiTinh ? 1 : 0)}, 
                        QueQuan = N'{queQuan}', 
                        Email = '{email}', 
                        SDT = '{sdt}'";
            sqlFunctions.QueryDatabase(update);
            MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // Đặt lại trạng thái các textbox
            txtHoTen.ReadOnly = true;
            dtpNgaySinh.Enabled = false;
            cbGioiTinh.Enabled = false;
            txtQueQuan.ReadOnly = true;
            txtEmail.ReadOnly = true;
            mskSDT.ReadOnly = true;
            btnThayDoi.Visible = true;
            btnHuy.Visible = false;
            btnLuu.Visible = false;
            Load_TT();
        }

        private void linkLabelDMK_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form f = new frmDMK();
            f.ShowDialog();
        }
    }
}
