using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.Application.Services;
using Quan_ly_ban_xe_may_2025.Application.Helpers;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Application.DTOs;

namespace Quan_ly_ban_xe_may_2025.Views
{
    public partial class UsHDB : UserControl
    {
        public UsHDB()
        {
            InitializeComponent();
        }
        private readonly HDBService _hdbService = new HDBService();
        private readonly ChiTietHDBService _cthdbService = new ChiTietHDBService();
        private readonly NhanVienService _nvService = new NhanVienService();
        private readonly KhachHangService _khService = new KhachHangService();
        private readonly HangService _hangService = new HangService();
        private List<HDB> dsHDB = new List<HDB>();
        private List<ChiTietHDB> dsCTHDB = new List<ChiTietHDB>();
        private List<NhanVien> dsNV = new List<NhanVien>();
        private List<KhachHang> dsKH = new List<KhachHang>();
        private List<Hang> dsHang = new List<Hang>();
        DataGridViewRow HDB_selectedRow = null;
        DataGridViewRow ChiTietHDB_selectedRow = null;

        public void UsHDB_Load(object sender, EventArgs e)
        {
            LoadData();
            // Trạng thái button
            btnHuy.Visible = false;
            btnLuu.Visible = false;
            // Trạng thái textbox
            txtDonGiaBan.ReadOnly = true;
            txtSoLuong.ReadOnly = true;
            txtGiamGia.ReadOnly = true;
            txtMaHDB.ReadOnly = true;
            txtTongTien.ReadOnly = true;
            txtThanhTien.ReadOnly = true;
            txtThue.ReadOnly = true;
            // Trạng thái comboBox
            cbNV.Enabled = false;
            cbKH.Enabled = false;
            cbMaHang.Enabled = false;
            // Trạng thái MaskertextBox
            mskNgayBan.ReadOnly = true;
            // Load dữ liệu vào comboBox
            cbTimkiem.Items.Clear();
            cbTimkiem.Items.Add(new { Value = 0, Text = "Tất cả" });
            cbTimkiem.Items.Add(new { Value = 1, Text = "Mã HDB" });
            cbTimkiem.Items.Add(new { Value = 2, Text = "Nhân viên" });
            cbTimkiem.Items.Add(new { Value = 3, Text = "Khách hàng" });
            cbTimkiem.Items.Add(new { Value = 4, Text = "Ngày bán" });
            cbTimkiem.DisplayMember = "Text";
            cbTimkiem.SelectedIndex = 0;
        }

        private void LoadData()
        {
            dsHDB = _hdbService.GetAll();
            dsNV = _nvService.GetAll();
            dsKH = _khService.GetAll();
            dsHang = _hangService.GetAll();
            // Bind DataGridView
            dgvHDB.Rows.Clear();
            foreach (var hdb in dsHDB)
            {
                dgvHDB.Rows.Add(hdb.MaDDH, hdb.MaNV, dsNV.FirstOrDefault(nv => nv.MaNV == hdb.MaNV)?.TenNV, hdb.MaKH, dsKH.FirstOrDefault(kh => kh.MaKH == hdb.MaKH)?.Ten, hdb.NgayMua.ToString("dd/MM/yyyy"), hdb.Thue, hdb.TongTien);
            }
            // Bind ComboBox
            ComboBoxHelper.Bind(cbNV, dsNV.Select(nv => new ComboBoxDTO { Value = nv.MaNV, Display = nv.TenNV }).ToList());
            ComboBoxHelper.Bind(cbKH, dsKH.Select(kh => new ComboBoxDTO { Value = kh.MaKH, Display = kh.Ten }).ToList());
            ComboBoxHelper.Bind(cbMaHang, dsHang.Select(h => new ComboBoxDTO { Value = h.MaHang, Display = h.TenHang }).ToList());
        }
        //----------------------------------//
        #region Tính lại tiền khi sửa
        // Hàm lấy tổng thành tiền các mặt hàng khác (ngoại trừ mặt hàng đang sửa)
        private decimal TinhTongTienNgoaiTruMatHangDangSua(string maHDB, string maHangDangSua)
        {
            // Lấy danh sách chi tiết HDB cho hóa đơn này (trừ mặt hàng đang sửa)
            var chiTietKhac = dsCTHDB.Where(ct => ct.MaDDH == maHDB && ct.MaHang != maHangDangSua);
            decimal sum = 0m;
            foreach (var ct in chiTietKhac)
            {
                sum += ct.SoLuong * (ct.ThanhTien / (ct.SoLuong > 0 ? ct.SoLuong : 1)); // hoặc ct.ThanhTien nếu đã tính sẵn
            }
            return sum;
        }

        // Hàm chính cập nhật ThanhTien và TongTien
        private void UpdateThanhTienVaTongTien(string maHDB, string maHangDangSua, decimal soLuong, decimal donGiaBan, decimal giamGia)
        {
            decimal thanhTien = soLuong * donGiaBan - giamGia;
            if (thanhTien < 0) thanhTien = 0;

            decimal tongTienKhac = TinhTongTienNgoaiTruMatHangDangSua(maHDB, maHangDangSua);
            decimal thue = 0.1m;
            decimal tongTien = (tongTienKhac + thanhTien) * (1 + thue);

            txtThanhTien.Text = thanhTien.ToString("N0");
            txtTongTien.Text = tongTien.ToString("N0");
        }

        // Hàm lấy dữ liệu từ TextBox, kiểm tra rồi gọi Update
        private void TinhTien()
        {
            if (btnHuy.Visible == true)
            {
                decimal soLuong, donGiaBan, giamGia;

                bool validSoLuong = decimal.TryParse(txtSoLuong.Text, out soLuong);
                bool validDonGiaBan = decimal.TryParse(txtDonGiaBan.Text, out donGiaBan);
                bool validGiamGia = decimal.TryParse(txtGiamGia.Text, out giamGia);

                if (validSoLuong && validDonGiaBan && validGiamGia)
                {
                    string maHDB = txtMaHDB.Text.Trim();
                    string maHangDangSua = cbMaHang.SelectedValue?.ToString() ?? "";

                    if (!string.IsNullOrEmpty(maHDB) && !string.IsNullOrEmpty(maHangDangSua))
                    {
                        UpdateThanhTienVaTongTien(maHDB, maHangDangSua, soLuong, donGiaBan, giamGia);
                    }
                    else
                    {
                        // Nếu mã hóa đơn hoặc mã hàng không hợp lệ thì để trống
                        txtThanhTien.Text = "";
                        txtTongTien.Text = "";
                    }
                }
                else
                {
                    txtThanhTien.Text = "";
                }
            }
        }
        #endregion
        //----------------------------------//
        #region KeyPress
        private void txtDonGiaBan_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void txtGiamGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void txtTimkiemHang_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbTimkiem.SelectedItem == "Tổng Tiền")
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                {
                    e.Handled = true;
                }
            }
        }
        #endregion
        //----------------------------------//
        #region TextChanged
        private void txtMaHDB_TextChanged(object sender, EventArgs e)
        {
            if (txtMaHDB.Text == "")
            {
                // Trang thái comboBox
                cbNV.Enabled = false;
                cbKH.Enabled = false;
                cbMaHang.Enabled = false;
                cbMaHang.SelectedIndex = 0;
                cbNV.SelectedIndex = 0;
                cbKH.SelectedIndex = 0;
                // Trạng thái textbox
                txtThue.Enabled = false;
                txtDonGiaBan.Enabled = false;
                txtSoLuong.Enabled = false;
                txtGiamGia.Enabled = false;
                // Trạng thái button
                btnHuy.Visible = false;
                btnLuu.Visible = false;
                btnXoa.Enabled = false;
                btnExcel.Enabled = false;
                btnSua.Enabled = false;
            }
        }

        private void cbNV_TextChanged(object sender, EventArgs e)
        {
            if (cbNV.SelectedValue != null && cbNV.SelectedValue is string)
            {
                lbMaNV.Text = cbNV.SelectedValue.ToString();
            }
            else
            {
                lbMaNV.Text = "";
            }
        }

        private void cbKH_TextChanged(object sender, EventArgs e)
        {
            if (cbKH.SelectedValue != null && cbKH.SelectedValue is string)
            {
                lbMaKH.Text = cbKH.SelectedValue.ToString();
            }
            else
            {
                lbMaKH.Text = "";
            }
        }

        private void txtTongTien_TextChanged(object sender, EventArgs e)
        {
            string input = txtTongTien.Text.Replace(",", "").Trim();
            if (decimal.TryParse(input, out decimal number))
            {
                txtTongTien.Text = number.ToString("N0");
                txtTongTien.SelectionStart = txtGiamGia.Text.Length;
            }
        }

        private void cbMaHang_TextChanged(object sender, EventArgs e)
        {
            if (cbMaHang.SelectedIndex == 0)
            {
                txtDonGiaBan.Enabled = false;
                txtDonGiaBan.Clear();
                txtSoLuong.Enabled = false;
                txtSoLuong.Clear();
                txtGiamGia.Enabled = false;
                txtGiamGia.Clear();
                txtThanhTien.Clear();
                lbMaHang.Text = "";
                pictureBox1.Image = null;
            }
            else
            {
                lbMaHang.Text = cbMaHang.SelectedValue?.ToString();
                // Trạng thái textbox
                txtDonGiaBan.Enabled = true;
                txtSoLuong.Enabled = true;
                txtGiamGia.Enabled = true;

                string maHang = cbMaHang.SelectedValue?.ToString();
                Application.Helpers.ImageHelper.ShowImageByMaHang(pictureBox1, maHang, "ProductImages");
                string maHDB = txtMaHDB.Text.Trim();

                if (!string.IsNullOrEmpty(maHang) && !string.IsNullOrEmpty(maHDB))
                {
                    // Tìm chi tiết hóa đơn trong dsCTHDB
                    var ct = dsCTHDB.FirstOrDefault(x => x.MaDDH == maHDB && x.MaHang == maHang);
                    if (ct != null)
                    {
                        txtDonGiaBan.Text = ct.DonGiaBan.ToString("N0");
                        txtSoLuong.Text = ct.SoLuong.ToString();
                        txtGiamGia.Text = ct.GiamGia.ToString("N0");
                        txtThanhTien.Text = ct.ThanhTien.ToString("N0");
                    }
                    else
                    {
                        txtDonGiaBan.Clear();
                        txtSoLuong.Clear();
                        txtGiamGia.Clear();
                        txtThanhTien.Clear();
                    }
                }
            }
        }

        private void txtDonGiaBan_TextChanged(object sender, EventArgs e)
        {
            string input = txtDonGiaBan.Text.Replace(",", "").Trim();
            if (decimal.TryParse(input, out decimal number))
            {
                txtDonGiaBan.Text = number.ToString("N0");
                txtDonGiaBan.SelectionStart = txtDonGiaBan.Text.Length;
            }
            TinhTien();
        }

        private void txtSoLuong_TextChanged(object sender, EventArgs e)
        {
            TinhTien();
        }

        private void txtGiamGia_TextChanged(object sender, EventArgs e)
        {
            string input = txtGiamGia.Text.Replace(",", "").Trim();
            if (decimal.TryParse(input, out decimal number))
            {
                txtGiamGia.Text = number.ToString("N0");
                txtGiamGia.SelectionStart = txtGiamGia.Text.Length;
            }
            TinhTien();
        }

        private void txtThanhTien_TextChanged(object sender, EventArgs e)
        {
            string input = txtThanhTien.Text.Replace(",", "").Trim();
            if (decimal.TryParse(input, out decimal number))
            {
                txtThanhTien.Text = number.ToString("N0");
                txtThanhTien.SelectionStart = txtGiamGia.Text.Length;
            }
        }

        private void txtTimkiemHang_TextChanged(object sender, EventArgs e)
        {
            if (cbTimkiem.SelectedItem == null)
            {
                dgvHDB.Rows.Clear();
                foreach (var hdb in dsHDB)
                {
                    dgvHDB.Rows.Add(hdb.MaDDH, hdb.MaNV, dsNV.FirstOrDefault(nv => nv.MaNV == hdb.MaNV)?.TenNV, hdb.MaKH, dsKH.FirstOrDefault(kh => kh.MaKH == hdb.MaKH)?.Ten, hdb.NgayMua.ToString("dd/MM/yyyy"), hdb.Thue, hdb.TongTien);
                }
                return;
            }

            dynamic selectedItem = cbTimkiem.SelectedItem;
            int selectedValue = selectedItem.Value;
            string keyword = txtTimkiem.Text.Trim().ToLower();

            IEnumerable<HDB> filtered = dsHDB;
            switch (selectedValue)
            {
                case 1: // Mã HDB
                    filtered = dsHDB.Where(hdb => hdb.MaDDH != null && hdb.MaDDH.ToLower().Contains(keyword));
                    break;
                case 2: // Nhân viên
                    filtered = dsHDB.Where(hdb => dsNV.FirstOrDefault(nv => nv.MaNV == hdb.MaNV)?.TenNV.ToLower().Contains(keyword) == true);
                    break;
                case 3: // Khách hàng
                    filtered = dsHDB.Where(hdb => dsKH.FirstOrDefault(kh => kh.MaKH == hdb.MaKH)?.Ten.ToLower().Contains(keyword) == true);
                    break;
                case 4: // Ngày bán
                    filtered = dsHDB.Where(hdb => hdb.NgayMua.ToString("dd/MM/yyyy").Contains(keyword));
                    break;
                default: // Tất cả
                    filtered = dsHDB.Where(hdb =>
                        (hdb.MaDDH != null && hdb.MaDDH.ToLower().Contains(keyword)) ||
                        (dsNV.FirstOrDefault(nv => nv.MaNV == hdb.MaNV)?.TenNV.ToLower().Contains(keyword) == true) ||
                        (dsKH.FirstOrDefault(kh => kh.MaKH == hdb.MaKH)?.Ten.ToLower().Contains(keyword) == true) ||
                        hdb.NgayMua.ToString("dd/MM/yyyy").Contains(keyword) ||
                        hdb.TongTien.ToString().Contains(keyword)
                    );
                    break;
            }

            dgvHDB.Rows.Clear();
            foreach (var hdb in filtered)
            {
                dgvHDB.Rows.Add(hdb.MaDDH, hdb.MaNV, dsNV.FirstOrDefault(nv => nv.MaNV == hdb.MaNV)?.TenNV, hdb.MaKH, dsKH.FirstOrDefault(kh => kh.MaKH == hdb.MaKH)?.Ten, hdb.NgayMua.ToString("dd/MM/yyyy"), hdb.Thue, hdb.TongTien);
            }
        }


        #endregion
        //----------------------------------//
        #region LoadDataGirdView
        // Xoá hàm cũ, binding qua entity
        public void Load_dgvCTHDB(string maHDB)
        {
            dsCTHDB = _cthdbService.GetByMaHDB(maHDB);
            dgvChiTietHDB.Rows.Clear();
            foreach (var ct in dsCTHDB)
            {
                dgvChiTietHDB.Rows.Add(ct.MaDDH, ct.MaHang, ct.DonGiaBan, ct.SoLuong, ct.GiamGia, ct.ThanhTien);
            }
        }
        #endregion
        //----------------------------------//
        #region DataGridView_CellClick
        private void dgvHDB_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvHDB.Rows.Count)
            {
                HDB_selectedRow = dgvHDB.Rows[e.RowIndex];
                string maHDB = HDB_selectedRow.Cells[0].Value.ToString();

                // Load chi tiết
                Load_dgvCTHDB(maHDB);

                // Hiển thị dữ liệu
                txtMaHDB.Text = maHDB;
                txtThue.Text = HDB_selectedRow.Cells[6].Value.ToString();
                txtTongTien.Text = HDB_selectedRow.Cells[7].Value.ToString();

                // Lấy dữ liệu cho comboBox
                cbNV.SelectedValue = HDB_selectedRow.Cells[1].Value.ToString(); // MaNV
                cbKH.SelectedValue = HDB_selectedRow.Cells[3].Value.ToString(); // MaKhach
                mskNgayBan.Text = HDB_selectedRow.Cells[5].Value.ToString();    // NgayBan

                // Load danh sách mã hàng trong hóa đơn (bind lại cbMaHang chỉ các mặt hàng thuộc hóa đơn này)
                var hangInHDB = dsCTHDB.Where(ct => ct.MaDDH == maHDB).Select(ct => ct.MaHang).Distinct().ToList();
                var hangList = dsHang.Where(h => hangInHDB.Contains(h.MaHang)).Select(h => new ComboBoxDTO { Value = h.MaHang, Display = h.TenHang }).ToList();
                ComboBoxHelper.Bind(cbMaHang, hangList);
                cbMaHang.Enabled = true;

                // Trạng thái textBox
                txtThue.ReadOnly = true;
                txtDonGiaBan.ReadOnly = true;
                txtSoLuong.ReadOnly = true;
                txtGiamGia.ReadOnly = true;
                // Trạng thái comboBox
                cbNV.Enabled = false;
                cbKH.Enabled = false;
                // Trạng thái button
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
                btnExcel.Enabled = true;
            }
        }

        private void dgvChiTietHDB_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ChiTietHDB_selectedRow = dgvChiTietHDB.Rows[e.RowIndex];
                string maHDB = ChiTietHDB_selectedRow.Cells[0].Value.ToString();
                string maHang = ChiTietHDB_selectedRow.Cells[1].Value.ToString();
                string donGiaBan = ChiTietHDB_selectedRow.Cells[2].Value.ToString();
                string soLuong = ChiTietHDB_selectedRow.Cells[3].Value.ToString();
                string giamGia = ChiTietHDB_selectedRow.Cells[4].Value.ToString();
                string thanhTien = ChiTietHDB_selectedRow.Cells[5].Value.ToString();

                // Trạng thái textbox
                txtDonGiaBan.ReadOnly = true;
                txtSoLuong.ReadOnly = true;
                txtGiamGia.ReadOnly = true;

                // Giá trị textbox
                cbMaHang.SelectedValue = maHang;
                txtDonGiaBan.Text = donGiaBan;
                txtSoLuong.Text = soLuong;
                txtGiamGia.Text = giamGia;
                txtThanhTien.Text = thanhTien;
                // PictureBox
                    Application.Helpers.ImageHelper.ShowImageByMaHang(pictureBox1, maHang, "ProductImages");
            }
        }
        #endregion
        //----------------------------------//
        #region Button_Click
        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maHDB = txtMaHDB.Text.Trim();
            string maHang = cbMaHang.SelectedValue?.ToString();
            string tenHang = cbMaHang.Text.Trim();

            if (string.IsNullOrEmpty(maHDB))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn trước khi xóa.");
                return;
            }

            // Xóa toàn bộ hóa đơn
            if (cbMaHang.SelectedIndex == 0)
            {
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa toàn bộ hóa đơn này không?", "Xác nhận", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    // Lấy toàn bộ chi tiết hóa đơn
                    var chiTietList = _cthdbService.GetByMaHDB(maHDB);
                    // Cộng số lượng vào dsHang
                    foreach (var ct in chiTietList)
                    {
                        var hang = dsHang.FirstOrDefault(h => h.MaHang == ct.MaHang);
                        if (hang != null)
                        {
                            // Giả sử có phương thức cập nhật số lượng trong HangService
                            _hangService.UpdateSoLuong(hang.MaHang, hang.SoLuong + ct.SoLuong);
                        }
                    }
                    // Xóa chi tiết hóa đơn
                    foreach (var ct in chiTietList)
                    {
                        _cthdbService.Delete(maHDB, ct.MaHang);
                    }
                    // Xóa hóa đơn
                    _hdbService.Delete(maHDB);
                    txtMaHDB.Clear();
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                    dgvChiTietHDB.Rows.Clear();
                    return;
                }
            }

            // Xóa một mặt hàng trong hóa đơn
            if (cbMaHang.SelectedIndex != 0 && !string.IsNullOrEmpty(maHang))
            {
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa mặt hàng này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    // Lấy chi tiết mặt hàng
                    var ct = dsCTHDB.FirstOrDefault(x => x.MaDDH == maHDB && x.MaHang == maHang);
                    if (ct != null)
                    {
                        var hang = dsHang.FirstOrDefault(h => h.MaHang == maHang);
                        if (hang != null)
                        {
                            _hangService.UpdateSoLuong(hang.MaHang, hang.SoLuong + ct.SoLuong);
                        }
                        _cthdbService.Delete(maHDB, maHang);
                        // Cập nhật lại tổng tiền hóa đơn
                        var chiTietConLai = _cthdbService.GetByMaHDB(maHDB);
                        decimal tongTien = chiTietConLai.Sum(x => x.ThanhTien);
                        _hdbService.UpdateTongTien(maHDB, tongTien);

                        // Nếu không còn mặt hàng nào thì xóa luôn hóa đơn
                        if (!chiTietConLai.Any())
                        {
                            _hdbService.Delete(maHDB);
                            txtMaHDB.Clear();
                            dgvChiTietHDB.Rows.Clear();
                        }
                        else
                        {
                            Load_dgvCTHDB(maHDB);
                        }
                        MessageBox.Show("Xóa thành công!");
                        LoadData();
                        cbMaHang.SelectedIndex = 0;
                        return;
                    }
                }
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaHDB.Text == "")
            {
                MessageBox.Show("Vui lòng chọn hóa đơn!", "Thông báo");
                return;
            }

            // Trạng thái button
            btnHuy.Visible = true;
            btnLuu.Visible = true;
            btnXoa.Enabled = false;
            btnExcel.Enabled = false;
            btnSua.Enabled = false;
            // Trạng thái comboBox
            cbNV.Enabled = true;
            cbKH.Enabled = true;
            cbMaHang.Enabled = true;
            // Trạng thái textbox
            txtDonGiaBan.ReadOnly = false;
            txtSoLuong.ReadOnly = false;
            txtGiamGia.ReadOnly = false;
            // Trạng thái DataGridView
            dgvHDB.Enabled = false;
            lbTitle.Text = "Sửa hóa đơn";
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {

            // Trạng thái button
            btnHuy.Visible = false;
            btnLuu.Visible = false;
            btnXoa.Enabled = true;
            btnExcel.Enabled = true;
            btnSua.Enabled = true;
            // Trạng thái comboBox
            cbNV.Enabled = false;
            cbKH.Enabled = false;
            cbMaHang.Enabled = false;
            // Trạng thái textbox
            txtDonGiaBan.ReadOnly = true;
            txtSoLuong.ReadOnly = true;
            txtGiamGia.ReadOnly = true;
            // Trạng thái DataGridView
            dgvHDB.Enabled = true;

            // Hoặc reset dữ liệu về đúng dữ liệu ban đầu từ hàng đang chọn
            txtMaHDB.Text = HDB_selectedRow.Cells[0].Value.ToString();
            cbNV.Text = HDB_selectedRow.Cells[1].Value.ToString();
            cbKH.Text = HDB_selectedRow.Cells[2].Value.ToString();
            txtThue.Text = HDB_selectedRow.Cells[4].Value.ToString();
            txtTongTien.Text = HDB_selectedRow.Cells[5].Value.ToString();

            // Cập nhật lại label mã nếu có
            lbMaNV.Text = cbNV.SelectedValue != null ? cbNV.SelectedValue.ToString() : "";
            lbMaKH.Text = cbKH.SelectedValue != null ? cbKH.SelectedValue.ToString() : "";
            lbTitle.Text = "Thông tin hóa đơn";
        }

        // Refresh dữ liệu lên control nếu sửa hóa đơn
        private void Load1(string maHDB)
        {
            var hdb = dsHDB.FirstOrDefault(h => h.MaDDH == maHDB);
            if (hdb != null)
            {
                txtMaHDB.Text = hdb.MaDDH;
                cbNV.SelectedValue = hdb.MaNV;
                cbKH.SelectedValue = hdb.MaKH;
                txtThue.Text = hdb.Thue.ToString();
                txtTongTien.Text = hdb.TongTien.ToString();
                cbMaHang.SelectedIndex = 0;
            }
        }

        // Refresh dữ liệu lên control nếu sửa chi tiết hóa đơn
        private void Load2(string maHDB, string maHang)
        {
            Load1(maHDB);
            var ct = dsCTHDB.FirstOrDefault(x => x.MaDDH == maHDB && x.MaHang == maHang);
            if (ct != null)
            {
                txtDonGiaBan.Text = ct.DonGiaBan.ToString("N0");
                txtSoLuong.Text = ct.SoLuong.ToString();
                txtGiamGia.Text = ct.GiamGia.ToString("N0");
                txtThanhTien.Text = ct.ThanhTien.ToString("N0");
            }
        }
        private void btnExcel_Click(object sender, EventArgs e)
        {
            var dtHDB = ToDataTableHDB(dsHDB);
            var dtCTHDB = ToDataTableCTHDB(dsCTHDB);
            var tables = new Dictionary<string, DataTable>
            {
                { "HoaDonBan", dtHDB },
                { "ChiTietHDB", dtCTHDB }
            };
            // Nếu muốn xuất nhiều sheet, cần mở rộng ExcelHelper
            Application.Helpers.ExcelHelper.ExportDataTableToExcel(dtHDB, "HoaDonBan");
        }

        private DataTable ToDataTableHDB(List<HDB> list)
        {
            var dt = new DataTable();
            dt.Columns.Add("Mã HDB");
            dt.Columns.Add("Mã NV");
            dt.Columns.Add("Mã KH");
            dt.Columns.Add("Ngày bán");
            dt.Columns.Add("Thuế", typeof(decimal));
            dt.Columns.Add("Tổng tiền", typeof(decimal));
            foreach (var h in list)
            {
                dt.Rows.Add(h.MaDDH, h.MaNV, h.MaKH, h.NgayMua.ToString("dd/MM/yyyy"), h.Thue, h.TongTien);
            }
            return dt;
        }

        private DataTable ToDataTableCTHDB(List<ChiTietHDB> list)
        {
            var dt = new DataTable();
            dt.Columns.Add("Mã HDB");
            dt.Columns.Add("Mã hàng");
            dt.Columns.Add("Số lượng", typeof(int));
            dt.Columns.Add("Giảm giá", typeof(decimal));
            dt.Columns.Add("Thành tiền", typeof(decimal));
            foreach (var ct in list)
            {
                dt.Rows.Add(ct.MaDDH, ct.MaHang, ct.SoLuong, ct.GiamGia, ct.ThanhTien);
            }
            return dt;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtThanhTien.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin hoặc chọn hủy!", "Thông báo");
                return;
            }
            string maHDB = txtMaHDB.Text.Trim();
            string maNV = lbMaNV.Text.Trim();
            string maKH = lbMaKH.Text.Trim();
            string maHang = cbMaHang.SelectedValue?.ToString();

            if (cbMaHang.SelectedIndex == 0)
            {
                // Sửa thông tin chung hóa đơn (NV, KH)
                if (cbNV.SelectedIndex == 0)
                {
                    MessageBox.Show("Vui lòng chọn nhân viên!", "Thông báo");
                    return;
                }
                if (cbKH.SelectedIndex == 0)
                {
                    MessageBox.Show("Vui lòng chọn khách hàng!", "Thông báo");
                    return;
                }
                // Lấy hóa đơn từ dsHDB
                var hdb = dsHDB.FirstOrDefault(h => h.MaDDH == maHDB);
                if (hdb != null)
                {
                    hdb.MaNV = maNV;
                    hdb.MaKH = maKH;
                    _hdbService.Update(hdb);
                    MessageBox.Show("Đã lưu!", "Thông báo");
                    Load1(maHDB);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy hóa đơn!", "Lỗi");
                }
            }
            else
            {
                // Sửa chi tiết hóa đơn
                if (cbNV.SelectedIndex == 0)
                {
                    MessageBox.Show("Vui lòng chọn nhân viên!", "Thông báo");
                    return;
                }
                if (cbKH.SelectedIndex == 0)
                {
                    MessageBox.Show("Vui lòng chọn khách hàng!", "Thông báo");
                    return;
                }
                if (txtDonGiaBan.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập đơn giá bán!", "Thông báo");
                    return;
                }
                if (txtSoLuong.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập số lượng!", "Thông báo");
                    return;
                }
                if (txtGiamGia.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập giảm giá!", "Thông báo");
                    return;
                }

                decimal soLuong = 0;
                decimal.TryParse(txtSoLuong.Text.Replace(",", "").Trim(), out soLuong);
                decimal donGiaBan = 0;
                decimal.TryParse(txtDonGiaBan.Text.Replace(",", "").Trim(), out donGiaBan);
                decimal giamGia = 0;
                decimal.TryParse(txtGiamGia.Text.Replace(",", "").Trim(), out giamGia);
                decimal thanhTien = 0;
                decimal.TryParse(txtThanhTien.Text.Replace(",", "").Trim(), out thanhTien);
                decimal tongTien = 0;
                decimal.TryParse(txtTongTien.Text.Replace(",", "").Trim(), out tongTien);

                // Update HDB entity
                var hdb = dsHDB.FirstOrDefault(h => h.MaDDH == maHDB);
                if (hdb != null)
                {
                    hdb.MaNV = maNV;
                    hdb.MaKH = maKH;
                    hdb.TongTien = tongTien;
                    _hdbService.Update(hdb);
                }

                // Update ChiTietHDB entity
                var ct = dsCTHDB.FirstOrDefault(x => x.MaDDH == maHDB && x.MaHang == maHang);
                if (ct != null)
                {
                    ct.DonGiaBan = donGiaBan;
                    ct.SoLuong = (int)soLuong;
                    ct.GiamGia = giamGia;
                    ct.ThanhTien = thanhTien;
                    _cthdbService.Insert(ct); // If you have Update, use Update. If not, Insert will overwrite.
                }

                MessageBox.Show("Đã lưu!", "Thông báo");
                Load2(maHDB, maHang);
            }

            // Trạng thái button
            btnHuy.Visible = false;
            btnLuu.Visible = false;
            btnXoa.Enabled = true;
            btnExcel.Enabled = true;
            btnSua.Enabled = true;
            // Trạng thái DataGridView
            dgvHDB.Enabled = true;
            lbTitle.Text = "THÔNG TIN HÓA ĐƠN";
        }
        private void btnPDF_Click(object sender, EventArgs e)
        {
            if (dgvHDB.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn trước khi xuất PDF.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataGridViewRow dgvRow = dgvHDB.CurrentRow;
                string maHDB = dgvRow.Cells[0].Value?.ToString() ?? "";
                if (string.IsNullOrEmpty(maHDB))
                {
                    MessageBox.Show("Mã hóa đơn không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Lấy hóa đơn và chi tiết từ entity/service
                var hdb = dsHDB.FirstOrDefault(h => h.MaDDH == maHDB);
                if (hdb == null)
                {
                    MessageBox.Show("Không tìm thấy hóa đơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var chiTietList = _cthdbService.GetByMaHDB(maHDB);
                if (chiTietList == null || chiTietList.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy chi tiết hóa đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                var tenNV = dsNV.FirstOrDefault(nv => nv.MaNV == hdb.MaNV)?.TenNV ?? "";
                var tenKhach = dsKH.FirstOrDefault(kh => kh.MaKH == hdb.MaKH)?.Ten ?? "";

                // Gọi hàm xuất PDF qua Helper (giả định PdfHelper.ExportHoaDonBan)
                try
                {
                    Application.Helpers.PdfHelper.ExportHoaDonBanToPdf(hdb, chiTietList, tenNV, tenKhach);
                    MessageBox.Show("Xuất PDF thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion
    }
}
