using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Application.Services;
using Quan_ly_ban_xe_may_2025.Views.FormBan;
using Quan_ly_ban_xe_may_2025.Application.Helpers;

namespace Quan_ly_ban_xe_may_2025.Views
{
    public partial class UsBanHang : UserControl
    {
        public UsBanHang()
        {
            InitializeComponent();
        }
        private readonly HangService _hangService = new HangService();
        private readonly NhanVienService _nhanVienService = new NhanVienService();
        private readonly KhachHangService _khachHangService = new KhachHangService();
        private readonly HDBService _hdbService = new HDBService();
        private readonly ChiTietHDBService _chiTietHDBService = new ChiTietHDBService();
        // Data sources
        private List<Hang>? _hangs;
        private List<NhanVien>? _nhanViens;
        private List<KhachHang>? _khachHangs;
        private DataGridViewRow? DMHang_selectedRow = null;// Hàng đã chọn dgvDMHang
        private DataGridViewRow? DMChon_selectedRow = null;// Hàng đã chọn dgvDMChon
        int SoLuong = 0; // Số lượng hàng trong kho
        private void UsBanHang_Load(object sender, EventArgs e)
        {
            // Trạng thái button
            btnTang.Enabled = false;
            btnGiam.Enabled = false;
            btnThemSP.Enabled = false;
            btnSuaSoLuong.Enabled = false;
            btnXoaSP.Enabled = false;
            // Trạng thái textbox
            txtSoLuong.Enabled = false;
            txtSoLuong.Text = "";
            txtGiamGia.Enabled = false;
            txtGiamGia.Text = "";
            txtTongTien.Text = 0.ToString("N0");
            txtMaHDB.Text = Guid.NewGuid().ToString().Substring(0, 8).ToUpper(); // Temporary unique code

            // Load data from Service
            _hangs = _hangService.GetAll();
            _nhanViens = _nhanVienService.GetAll();
            _khachHangs = _khachHangService.GetAll();

            // Bind to DataGridView
            dgvDMHang.DataSource = _hangs ?? new List<Hang>();
            dgvDMHang.ReadOnly = true;
            dgvDMChon.ReadOnly = true;

            // Bind comboboxes
            cbNV.DataSource = _nhanViens;
            cbNV.DisplayMember = "TenNV";
            cbNV.ValueMember = "MaNV";

            cbKhach.DataSource = _khachHangs;
            cbKhach.DisplayMember = "Ten";
            cbKhach.ValueMember = "MaKH";

            // Search filter
            cbTimkiem.Items.Clear();
            cbTimkiem.Items.Add(new ComboBoxItem { Value = "0", Display = "Tất cả" });
            cbTimkiem.Items.Add(new ComboBoxItem { Value = "1", Display = "Mã hàng" });
            cbTimkiem.Items.Add(new ComboBoxItem { Value = "2", Display = "Tên hàng" });
            cbTimkiem.Items.Add(new ComboBoxItem { Value = "3", Display = "Thể loại" });
            cbTimkiem.Items.Add(new ComboBoxItem { Value = "4", Display = "Phân khối" });
            cbTimkiem.Items.Add(new ComboBoxItem { Value = "5", Display = "Màu sắc" });
            cbTimkiem.DisplayMember = "Display";
            cbTimkiem.ValueMember = "Value";
            cbTimkiem.SelectedIndex = 0;
        }

        //----------------------------------//
        #region ComboBox_SelectedIndexChanged
        private void cbMaNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbNV.SelectedValue != null)
                txtMaNV.Text = cbNV.SelectedValue.ToString();
        }

        private void cbMaKhach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbKhach.SelectedValue != null)
                txtMaKhach.Text = cbKhach.SelectedValue.ToString();
        }
        #endregion
        //----------------------------------//
        #region TextChanged
        // Định dạng hiển thị txtGiamGia
        private void txtGiamGia_TextChanged(object sender, EventArgs e)
        {
            if (txtGiamGia.Focused)
            {
                string input = txtGiamGia.Text.Replace(",", "").Trim();
                if (decimal.TryParse(input, out decimal number))
                {
                    txtGiamGia.Text = number.ToString("N0");
                    txtGiamGia.SelectionStart = txtGiamGia.Text.Length;
                }
            }
        }
        // Chỉ cho nhập số vao txtGiamGia
        private void txtGiamGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho nhập số và phím điều hướng
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtTimkiem_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtTimkiem.Text.Trim().ToLower();
                if (_hangs == null)
                {
                    dgvDMHang.DataSource = new List<Hang>();
                    return;
                }
                if (string.IsNullOrEmpty(searchText))
                {
                    dgvDMHang.DataSource = _hangs;
                    return;
                }

                var filtered = _hangs;
                var selected = cbTimkiem.SelectedItem as ComboBoxItem;
                switch (selected?.Value)
                {
                    case "1": // Mã hàng
                        filtered = _hangs.Where(h => h.MaHang != null && h.MaHang.ToLower().Contains(searchText)).ToList();
                        break;
                    case "2": // Tên hàng
                        filtered = _hangs.Where(h => h.TenHang != null && h.TenHang.ToLower().Contains(searchText)).ToList();
                        break;
                    case "3": // Thể loại
                        filtered = _hangs.Where(h => h.MaLoai != null && h.MaLoai.ToLower().Contains(searchText)).ToList();
                        break;
                    case "4": // Phân khối
                        filtered = _hangs.Where(h => h.PhanKhoi.ToString().Contains(searchText)).ToList();
                        break;
                    case "5": // Màu sắc
                        filtered = _hangs.Where(h => h.MaMau != null && h.MaMau.ToLower().Contains(searchText)).ToList();
                        break;
                    default:
                        filtered = _hangs.Where(h =>
                            (h.MaHang != null && h.MaHang.ToLower().Contains(searchText)) ||
                            (h.TenHang != null && h.TenHang.ToLower().Contains(searchText)) ||
                            (h.MaLoai != null && h.MaLoai.ToLower().Contains(searchText)) ||
                            h.PhanKhoi.ToString().Contains(searchText) ||
                            (h.MaMau != null && h.MaMau.ToLower().Contains(searchText))
                        ).ToList();
                        break;
                }
                dgvDMHang.DataSource = filtered;
        }
        #endregion
        //----------------------------------//
        ////Hàm tính tổng tiền
        private void TongTien()
        {
            decimal tongTien = 0;

            foreach (DataGridViewRow row in dgvDMChon.Rows)
            {
                if (row.IsNewRow) continue;

                decimal thanhTien = 0;
                decimal.TryParse(row.Cells["ThanhTien"].Value?.ToString(), out thanhTien);
                decimal giamGia = 0;
                decimal.TryParse(txtGiamGia.Text.Replace(",", "").Trim(), out giamGia);

                tongTien += (thanhTien - giamGia);

            }

            tongTien *= 1.1m; // tính thuế VAT 10%

            if (tongTien < 0) tongTien = 0;

            txtTongTien.Text = tongTien.ToString("N0"); // ví dụ: 1,000,000
        }
        //----------------------------------//
        #region DataGridView_CellClick
        private void dgvDMHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvDMHang.Rows[e.RowIndex];
                string maHang = row.Cells["MaHang"].Value?.ToString() ?? string.Empty;
                txtGiamGia.Enabled = true;
                DMHang_selectedRow = dgvDMHang.Rows[e.RowIndex];
                // Hiển thị ảnh bằng ImageHelper
                ImageHelper.ShowImageByMaHang(pictureBox1, maHang, "ProductImages"); 
                int.TryParse(DMHang_selectedRow.Cells["SoLuong"].Value.ToString(), out SoLuong);
                if (SoLuong == 0)
                {
                    MessageBox.Show("Sản phẩm này đã hết hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // Setup textbox
                txtGiamGia.Enabled = true;
                txtGiamGia.Text = "0";
                txtSoLuong.Enabled = true;
                txtSoLuong.Text = "1";
                // Setup button
                btnTang.Enabled = true;
                btnGiam.Enabled = false;
                btnThemSP.Enabled = true;
            }
            else
            {
                DMHang_selectedRow = null;
                txtSoLuong.Enabled = false;
            }
        }

        private void dgvDMChon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DMChon_selectedRow = dgvDMChon.Rows[e.RowIndex];
                string maHang = DMChon_selectedRow.Cells["MaHang"].Value?.ToString() ?? string.Empty;
                btnXoaSP.Enabled = true;
                btnSuaSoLuong.Enabled = true;
                if (!string.IsNullOrEmpty(maHang))
                    ImageHelper.ShowImageByMaHang(pictureBox1, maHang, "ProductImages");
            }
            else
            {
                DMChon_selectedRow = null;
                btnXoaSP.Enabled = false;
                btnSuaSoLuong.Enabled = false;
            }
        }
        #endregion
        //----------------------------------//
        #region Button_Click
        private void btnTang_Click(object sender, EventArgs e)
        {
            int sl = int.TryParse(txtSoLuong.Text, out sl) ? sl : 1;
            if (sl < SoLuong)
            {
                sl++;
                txtSoLuong.Text = sl.ToString();
            }
            // Nếu cần chọn lại dòng hiện tại:
            if (dgvDMChon.CurrentRow != null)
            {
                DMChon_selectedRow = dgvDMChon.CurrentRow;
                string maHang = DMChon_selectedRow.Cells["MaHang"].Value?.ToString() ?? string.Empty;
            }
            btnGiam.Enabled = sl > 1;
        }

        private void btnGiam_Click(object sender, EventArgs e)
        {
            int sl = int.TryParse(txtSoLuong.Text, out sl) ? sl : 1;

            if (sl > 1)
            {
                sl--;
                txtSoLuong.Text = sl.ToString();
            }

            btnGiam.Enabled = sl > 1;
            btnTang.Enabled = sl < SoLuong;
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            int sl;
            if (!int.TryParse(txtSoLuong.Text, out sl) || sl <= 0)
            {
                MessageBox.Show("Vui lòng nhập đúng số lượng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (sl > SoLuong)
            {
                MessageBox.Show("Không đủ số lượng hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (DMHang_selectedRow != null)
            {
                string maHang = DMHang_selectedRow.Cells["MaHang"].Value?.ToString() ?? string.Empty;
                string tenHang = DMHang_selectedRow.Cells["TenHang"].Value?.ToString() ?? string.Empty;
                string theLoai = DMHang_selectedRow.Cells["TenLoai"].Value?.ToString() ?? string.Empty;
                string phanKhoi = DMHang_selectedRow.Cells["PhanKhoi"].Value?.ToString() ?? string.Empty;
                string tenMau = DMHang_selectedRow.Cells["TenMau"].Value?.ToString() ?? string.Empty;
                decimal donGiaBan = Convert.ToDecimal(DMHang_selectedRow.Cells["DonGiaBan"].Value);
                decimal giamGia = 0;
                decimal.TryParse(txtGiamGia.Text.Replace(",", "").Trim(), out giamGia);

                bool daTonTai = false;

                foreach (DataGridViewRow row in dgvDMChon.Rows)
                {
                    if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() == maHang)
                    {
                        int soLuongHienTai = Convert.ToInt32(row.Cells[5].Value);
                        int soLuongMoi = soLuongHienTai + sl;

                        if (soLuongMoi > SoLuong + soLuongHienTai) // kiểm tra vượt kho
                        {
                            MessageBox.Show("Số lượng không đủ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        row.Cells[5].Value = soLuongMoi;

                        // Cập nhật lại thành tiền
                        decimal thanhTien = soLuongMoi * donGiaBan - giamGia;
                        if (thanhTien < 0)
                            thanhTien = 0;

                        row.Cells[8].Value = thanhTien;

                        daTonTai = true;
                        break;
                    }
                }

                SoLuong -= sl;

                if (!daTonTai)
                {
                    decimal thanhTien = sl * donGiaBan - giamGia;
                    if (thanhTien < 0)
                        thanhTien = 0;

                    dgvDMChon.Rows.Add(maHang, tenHang, theLoai, phanKhoi, tenMau, sl, donGiaBan, giamGia, thanhTien);
                }
                // Setup lại textbox
                txtGiamGia.Enabled = false;
                txtGiamGia.Text = "";
                txtSoLuong.Enabled = false;
                txtSoLuong.Text = "";
                // Setup lại button
                btnTang.Enabled = false;
                btnGiam.Enabled = false;
                btnThemSP.Enabled = false;

                MessageBox.Show("Thêm vào giỏ hàng thành công", "Thông báo", MessageBoxButtons.OK);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            TongTien();
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            if (DMChon_selectedRow != null)
            {
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này không?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result == DialogResult.OK)
                {
                    int sl = Convert.ToInt32(DMChon_selectedRow.Cells[5].Value);
                    SoLuong += sl;// Thêm lại vào số lượng kho
                    dgvDMChon.Rows.Remove(DMChon_selectedRow);
                    DMChon_selectedRow = null;
                    btnXoaSP.Enabled = false;
                    btnSuaSoLuong.Enabled = false;
                }
                else
                {
                    return;
                }
            }
            TongTien();
        }

        private void btnSuaSoLuong_Click(object sender, EventArgs e)
        {
            if (DMChon_selectedRow == null || DMHang_selectedRow == null)
                return;
            int SoLuongChon = Convert.ToInt32(DMChon_selectedRow.Cells["SL"].Value);
            int SoLuongKho = Convert.ToInt32(DMHang_selectedRow.Cells["SoLuong"].Value);
            frmSuaSLB f = new frmSuaSLB(SoLuongChon, SoLuongKho);
            if (f.ShowDialog() == DialogResult.OK)
            {
                DMChon_selectedRow.Cells["SL"].Value = f.SoLuongMoi;
            }
            TongTien();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbNV.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtMaKhach.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbKhach.Focus();
                return;
            }
            if (dgvDMChon.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có sản phẩm nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thanh toán không?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.Cancel)
                return;

            // Lưu hóa đơn bán qua Service
            string maHDB = txtMaHDB.Text;
            string maNV = txtMaNV.Text;
            string maKhach = txtMaKhach.Text;
            decimal thue = 0.1m;
            decimal tongTien = Convert.ToDecimal(txtTongTien.Text);
            DateTime ngayBan = DateTime.Today;
            var hdb = new HDB
            {
                MaDDH = maHDB,
                MaNV = maNV,
                MaKH = maKhach,
                NgayMua = ngayBan,
                Thue = thue,
                TongTien = tongTien
            };
            _hdbService.Insert(hdb);

            // Lưu chi tiết hóa đơn bán qua Service
            foreach (DataGridViewRow row in dgvDMChon.Rows)
            {
                if (row.IsNewRow)
                    continue;
                var maHang = row.Cells["MaHang"].Value?.ToString();
                if (string.IsNullOrEmpty(maHang)) continue;
                var ct = new ChiTietHDB
                {
                    MaDDH = maHDB,
                    MaHang = maHang,
                    SoLuong = Convert.ToInt32(row.Cells["SL"].Value),
                    GiamGia = Convert.ToDecimal(row.Cells["GiamGia"].Value),
                    ThanhTien = Convert.ToDecimal(row.Cells["ThanhTien"].Value)
                };
                _chiTietHDBService.Insert(ct);
            }

            // Cập nhật lại số lượng hàng trong kho qua Service
            foreach (DataGridViewRow row in dgvDMChon.Rows)
            {
                if (row.IsNewRow)
                    continue;
                var maHang = row.Cells["MaHang"].Value?.ToString();
                if (string.IsNullOrEmpty(maHang)) continue;
                int soLuong = Convert.ToInt32(row.Cells["SL"].Value);
                _hangService.UpdateSoLuong(maHang, soLuong);
            }
            // Reload lại danh sách hàng
            _hangs = _hangService.GetAll();
            dgvDMHang.DataSource = null;
            dgvDMHang.DataSource = _hangs;

            // Reset các button
            btnTang.Enabled = false;
            btnGiam.Enabled = false;
            btnThemSP.Enabled = false;
            btnSuaSoLuong.Enabled = false;
            btnXoaSP.Enabled = false;
            // Reset các textbox
            txtSoLuong.Enabled = false;
            txtSoLuong.Text = "";
            txtMaHDB.Text = CodeHelper.TaoMaHDB();
            txtGiamGia.Enabled = false;
            txtGiamGia.Text = "";
            txtTongTien.Text = "";
            // Reset combobox
            cbNV.SelectedIndex = 0;
            cbKhach.SelectedIndex = 0;
            // Xóa dữ liệu trong dgvDMChon
            dgvDMChon.Rows.Clear();

            // Thông báo thành công
            MessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        #endregion
    }
}


