using Quan_ly_ban_xe_may_2025.Application.Helpers;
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
using Quan_ly_ban_xe_may_2025.Application.Services;
using Quan_ly_ban_xe_may_2025.Domain.Entities;

namespace Quan_ly_ban_xe_may_2025.FormNCC
{
    public partial class frmNCC_sua : Form
    {
        public frmNCC_sua(String ma, String ten, String diaChi, String sdt)
        {
            InitializeComponent();
            txtMa.Text = ma;
            txtTen.Text = ten;
            txtDiaChi.Text = diaChi;
            txtSDT.Text = sdt;
        }
        private readonly NCCService _nccService = new NCCService();
        private void frmNCC_sua_Load(object sender, EventArgs e)
        {
            txtMa.Enabled = false;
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
            var ncc = new NCC(txtMa.Text, txtTen.Text, txtDiaChi.Text, txtSDT.Text);
            string error;
            if (_nccService.Update(ncc, out error))
            {
                MessageBox.Show("Sửa thông tin nhà cung cấp thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(error ?? "Sửa thông tin nhà cung cấp thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Close();
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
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
