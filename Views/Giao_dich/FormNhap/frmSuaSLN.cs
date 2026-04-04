using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quan_ly_ban_xe_may_2025.Views.FormNhap
{
    public partial class frmSuaSLN : Form
    {
        private int soLuongChon;
        public int SoLuongMoi { get; private set; }
        public frmSuaSLN(int SoLuongChon)
        {
            soLuongChon = SoLuongChon;
            InitializeComponent();
            txtSoLuong.Text = soLuongChon.ToString();
            txtSoLuong.SelectAll();
            txtSoLuong.Focus();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            int sl;
            if (!int.TryParse(txtSoLuong.Text.Trim(), out sl) || sl <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ! Vui lòng nhập lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SoLuongMoi = sl;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
