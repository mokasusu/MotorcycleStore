using System;
using System.Collections;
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

namespace Quan_ly_ban_xe_may_2025.Views.FormDMHang
{
    public partial class frmHang_Them : Form
    {
        public frmHang_Them()
        {
            InitializeComponent();
        }
        private readonly Application.Services.HangService _hangService = new Application.Services.HangService();
        private string selectedImagePath = null;
        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }
        public String maHangSX()
        {
            String hang = "";
            if (cbMaHangSX.SelectedIndex == 1) hang = "HO";
            if (cbMaHangSX.SelectedIndex == 2) hang = "YA";
            if (cbMaHangSX.SelectedIndex == 3) hang = "SU";
            return hang;
        }
        public String maLoai()
        {
            String loai = "";
            if (cbMaLoai.SelectedIndex == 1) loai = "01";
            if (cbMaLoai.SelectedIndex == 2) loai = "02";
            if (cbMaLoai.SelectedIndex == 3) loai = "03";
            return loai;
        }
        public void id()
        {
            txtMaHang.Text = maHangSX() + maLoai();
        }
        public void khoiTaoIDHang()
        {
            txtMaHang.Text += txtPhanKhoi.Text;
            String ID = txtMaHang.Text;
            String query = "select max(RIGHT(MaHang, LEN(MaHang) - 2 - LEN(MaLoai) - LEN(PhanKhoi))) " +
            "from tblDMHang where LEFT(MaHang, (4 + LEN(PhanKhoi))) = N'" + ID + "'";
            SqlConnection con = new DBConnection().Connect();
            SqlCommand cmd = new SqlCommand(query, con);
            object result = cmd.ExecuteScalar();
            int stt = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) + 1 : 1;
            if (stt <= 9)
            {
                txtMaHang.Text += "00";
            }
            if (stt >= 10 && stt <= 99)
            {
                txtMaHang.Text += "0";
            }
            txtMaHang.Text += stt.ToString();
        }
        private void frmHang_Them_Load(object sender, EventArgs e)
        {
            cbMaLoai.DataSource = _hangService.GetLookup("tblTheLoai");
            cbMaLoai.ValueMember = "MaLoai";
            cbMaLoai.DisplayMember = "MaLoai";

            cbMaMau.DataSource = _hangService.GetLookup("tblMauSac");
            cbMaMau.ValueMember = "MaMau";
            cbMaMau.DisplayMember = "MaMau";

            cbMaNuocSX.DataSource = _hangService.GetLookup("tblNuocSX");
            cbMaNuocSX.ValueMember = "MaNuocSX";
            cbMaNuocSX.DisplayMember = "MaNuocSX";

            cbMaPhanh.DataSource = _hangService.GetLookup("tblPhanhXe");
            cbMaPhanh.ValueMember = "MaPhanh";
            cbMaPhanh.DisplayMember = "MaPhanh";

            cbMaHangSX.DataSource = _hangService.GetLookup("tblHangSX");
            cbMaHangSX.ValueMember = "MaHangSX";
            cbMaHangSX.DisplayMember = "MaHangSX";

            cbMaNCC.DataSource = _hangService.GetLookup("tblNhaCungCap");
            cbMaNCC.ValueMember = "MaNCC";
            cbMaNCC.DisplayMember = "MaNCC";
        }

        private void cbMaLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView drv = cbMaLoai.SelectedItem as DataRowView;
            if (drv != null)
            {
                txtTenLoai.Text = drv["TenLoai"].ToString();
            }
            else
            {
                txtTenLoai.Text = string.Empty;
            }
            maLoai();
            id();
            txtPhanKhoi.Text = "";
        }

        private void cbMaMau_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView drv = cbMaMau.SelectedItem as DataRowView;
            if (drv != null)
            {
                txtTenMau.Text = drv["TenMau"].ToString();
            }
            else
            {
                txtTenMau.Text = string.Empty;
            }
        }

        private void cbMaPhanh_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView drv = cbMaPhanh.SelectedItem as DataRowView;
            if (drv != null)
            {
                txtTenPhanh.Text = drv["TenPhanh"].ToString();
            }
            else
            {
                txtTenPhanh.Text = string.Empty;
            }
        }

        private void cbMaNuocSX_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView drv = cbMaNuocSX.SelectedItem as DataRowView;
            if (drv != null)
            {
                txtTenNuocSX.Text = drv["TenNuocSX"].ToString();
            }
            else
            {
                txtTenNuocSX.Text = string.Empty;
            }
        }

        private void txtNamSX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDungTichXang_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPhanKhoi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDonGiaNhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDonGiaBan_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtThoiGianBaoHanh_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        public void resetTextBox()
        {
            txtMaHang.Text = "";
            txtNamSX.Text = "";
            txtTenHang.Text = "";
            txtSoLuong.Text = "";
            txtDonGiaBan.Text = "";
            txtDonGiaNhap.Text = "";
            txtThoiGianBaoHanh.Text = "";
            txtDungTichXang.Text = "";
            txtPhanKhoi.Text = "";
            txtTenLoai.Text = "";
            txtTenMau.Text = "";
            txtTenNuocSX.Text = "";
            txtTenPhanh.Text = "";
            txtHangSX.Text = "";
            txtNhaCungCap.Text = "";

            cbMaLoai.SelectedIndex = 0;
            cbMaMau.SelectedIndex = 0;
            cbMaNuocSX.SelectedIndex = 0;
            cbMaPhanh.SelectedIndex = 0;
            cbMaHangSX.SelectedIndex = 0;
            cbMaNCC.SelectedIndex = 0;

            txtSoLuong.Text = "0";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Gather data from UI
            var hang = new Domain.Entities.Hang(
                txtMaHang.Text,
                txtTenHang.Text,
                cbMaLoai.Text,
                cbMaHangSX.Text,
                cbMaMau.Text,
                int.TryParse(txtNamSX.Text, out var namSX) ? namSX : 0,
                cbMaPhanh.Text,
                int.TryParse(txtPhanKhoi.Text, out var phanKhoi) ? phanKhoi : 0,
                decimal.TryParse(txtDungTichXang.Text, out var dungTich) ? dungTich : 0,
                cbMaNuocSX.Text,
                int.TryParse(txtSoLuong.Text, out var soLuong) ? soLuong : 0,
                decimal.TryParse(txtDonGiaNhap.Text, out var donGiaNhap) ? donGiaNhap : 0,
                decimal.TryParse(txtDonGiaBan.Text, out var donGiaBan) ? donGiaBan : 0,
                int.TryParse(txtThoiGianBaoHanh.Text, out var baoHanh) ? baoHanh : 0,
                cbMaNCC.Text
            );

            // Validate
            if (!_hangService.Validate(hang, out string error))
            {
                MessageBox.Show(error, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check image
            if (selectedImagePath == null)
            {
                MessageBox.Show("Vui lòng chọn ảnh!", "Thông báo");
                return;
            }
            // TODO: Implement image save logic if needed

            int rowEffect = _hangService.Insert(hang);
            if (rowEffect != 0)
            {
                MessageBox.Show("Thêm hàng thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                resetTextBox();
                pictureBox1.Image = null;
                selectedImagePath = null;
            }
            else
            {
                MessageBox.Show("Thêm hàng thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void cbMaHangSX_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView drv = cbMaHangSX.SelectedItem as DataRowView;
            if (drv != null)
            {
                txtHangSX.Text = drv["TenHangSX"].ToString();
            }
            else
            {
                txtHangSX.Text = string.Empty;
            }
            maHangSX();
            id();
            txtPhanKhoi.Text = "";
        }

        private void txtDonGiaNhap_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtDonGiaNhap.Text, out var donGiaNhap))
            {
                txtDonGiaBan.Text = _hangService.CalcDonGiaBan(donGiaNhap).ToString();
            }
        }

        private void txtHangSX_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbMaNCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView drv = cbMaNCC.SelectedItem as DataRowView;
            if (drv != null)
            {
                txtNhaCungCap.Text = drv["TenNCC"].ToString();
            }
            else
            {
                txtNhaCungCap.Text = string.Empty;
            }
        }

        private void txtPhanKhoi_TextChanged(object sender, EventArgs e)
        {
            id();
            khoiTaoIDHang();
        }

        
        
        private void btnOpen_Click(object sender, EventArgs e)
        {
            selectedImagePath = SqlFunctions.ChonAnh(pictureBox1);
        }
    }
}