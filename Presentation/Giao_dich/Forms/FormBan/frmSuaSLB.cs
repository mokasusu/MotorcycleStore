using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quan_ly_ban_xe_may_2025.Views.FormBan
{
    public partial class frmSuaSLB : Form
    {
        private int soLuongChon;
        private int soLuongKho;
        public int SoLuongMoi { get; private set; }
        public frmSuaSLB(int SoLuongChon, int SoLuongKho)
        {
            InitializeComponent();
            soLuongChon = SoLuongChon;
            soLuongKho = SoLuongKho;
            txtSoLuong.Text = soLuongChon.ToString();
            txtSoLuong.SelectAll();
            txtSoLuong.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int sl;
            if (!int.TryParse(txtSoLuong.Text.Trim(), out sl) || sl <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ. Vui lòng nhập lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (sl > soLuongKho)
            {
                MessageBox.Show($"trong kho chỉ còn {soLuongKho} xe. Vui lòng nhập lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
