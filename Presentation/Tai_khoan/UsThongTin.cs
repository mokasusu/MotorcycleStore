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
using Quan_ly_ban_xe_may_2025.Application.Services;

namespace Quan_ly_ban_xe_may_2025.Views
{
    public partial class UsThongTin : UserControl
    {
        public UsThongTin()
        {
            InitializeComponent();
        }

        private readonly TaiKhoanService _taiKhoanService = new TaiKhoanService();
        public string CurrentUsername { get; set; } = string.Empty;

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
            var tk = _taiKhoanService.FindByUsername(CurrentUsername);
            if (tk != null)
            {
                txtHoTen.Text = tk.HoTen;
                dtpNgaySinh.Value = tk.NgaySinh ?? DateTime.Now;
                cbGioiTinh.SelectedValue = tk.GioiTinh ?? false;
                txtQueQuan.Text = tk.QueQuan;
                txtEmail.Text = tk.Email;
                mskSDT.Text = tk.SDT;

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
            var tk = _taiKhoanService.FindByUsername(CurrentUsername);
            if (tk == null)
            {
                MessageBox.Show("Không tìm thấy tài khoản hiện tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            tk.HoTen = hoTen;
            tk.NgaySinh = ngaySinh;
            tk.GioiTinh = gioiTinh;
            tk.QueQuan = queQuan;
            tk.Email = email;
            tk.SDT = sdt;
            _taiKhoanService.Update(tk);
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
            var f = new frmDMK();
            f.CurrentUsername = CurrentUsername;
            f.ShowDialog();
        }
    }
}
