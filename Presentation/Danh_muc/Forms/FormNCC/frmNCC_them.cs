using System;
using System.Collections;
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
using Quan_ly_ban_xe_may_2025.Application.Services;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Application.Helpers;

namespace Quan_ly_ban_xe_may_2025.FormNCC
{
    public partial class frmNCC_them : Form
    {
        public frmNCC_them()
        {
            InitializeComponent();
        }
        private readonly NCCService _nccService = new NCCService();
        private void khoiTaoIDNCC()
        {
            // Sinh mã NCC mới theo chuẩn NCC + 3 số random
            txtMaNcc.Text = "NCC" + new Random().Next(1, 1000).ToString("D3");
        }
        private void frmNCC_them_Load(object sender, EventArgs e)
        {
            khoiTaoIDNCC();
        }
        public void resetTextBox()
        {
            txtTenNcc.Text = "";
            txtDiaChi.Text = "";
            txtSDT.Text = "";
        }
        private void btnLuu_Click_1(object sender, EventArgs e)
        {
            if (!ValidHelper.IsNotEmpty(txtTenNcc))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ dữ liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenNcc.Focus();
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
            var ncc = new NCC(txtMaNcc.Text, txtTenNcc.Text, txtDiaChi.Text, txtSDT.Text);
            string error;
            if (_nccService.Insert(ncc, out error))
            {
                MessageBox.Show("Thêm nhà cung cấp thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                khoiTaoIDNCC();
                resetTextBox();
                txtTenNcc.Focus();
            }
            else
            {
                MessageBox.Show(error ?? "Thêm nhà cung cấp thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click_1(object sender, EventArgs e)
        {

            Close();
        }

        private void txtSDT_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
