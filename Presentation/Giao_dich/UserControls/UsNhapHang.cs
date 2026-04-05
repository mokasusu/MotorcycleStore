using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Quan_ly_ban_xe_may_2025.Views.FormNhap;
using Quan_ly_ban_xe_may_2025.Views.FormBan;

namespace Quan_ly_ban_xe_may_2025.Views
{
    public partial class UsNhapHang : UserControl
    {
        public UsNhapHang()
        {
            InitializeComponent();
        }

        // Hybrid: Use services/entities only
        private readonly Application.Services.HangService _hangService = new Application.Services.HangService();
        private readonly Application.Services.HDNService _hdnService = new Application.Services.HDNService();
        private readonly Application.Services.NhanVienService _nvService = new Application.Services.NhanVienService();
        private readonly Application.Services.NCCService _nccService = new Application.Services.NCCService();
        private readonly List<Domain.Entities.Hang> _hangList = new List<Domain.Entities.Hang>();
        private readonly List<Domain.Entities.NhanVien> _nvList = new List<Domain.Entities.NhanVien>();
        private readonly List<Domain.Entities.NCC> _nccList = new List<Domain.Entities.NCC>();
        private readonly List<Domain.Entities.ChiTietHDN> _chonList = new List<Domain.Entities.ChiTietHDN>();
        private DataGridViewRow? DMHang_selectedRow = null;// Hàng đã chọn dgvDMHang
        private DataGridViewRow? DMChon_selectedRow = null;// Hàng đã chọn dgvDMChon

        private void UsNhapHang_Load(object sender, EventArgs e)
        {
            // setup button
            btnGiam.Enabled = false;
            btnTang.Enabled = false;
            btnThemSP.Enabled = false;
            btnSuaSoLuong.Enabled = false;
            btnXoaSP.Enabled = false;

            // setup textbox
            txtSoLuong.Enabled = false;
            txtMaHDN.Enabled = false;
            txtMaHDN.Text = Application.Helpers.CodeHelper.TaoMaHDN();
            txtTongTien.Text = "";

            // setup combobox
            var nccItems = _nccService.GetAll();
            var nvItems = _nvService.GetAll();
            _nccList.Clear(); _nccList.AddRange(nccItems);
            _nvList.Clear(); _nvList.AddRange(nvItems);
            var nccCombo = nccItems.Select(n => new Application.DTOs.ComboBoxDTO { Value = n.MaNCC, Display = n.TenNCC }).ToList();
            var nvCombo = nvItems.Select(n => new Application.DTOs.ComboBoxDTO { Value = n.MaNV, Display = n.TenNV }).ToList();
            ComboBoxHelper.Bind(cbNCC, nccCombo);
            ComboBoxHelper.Bind(cbNV, nvCombo);

            // setup datagridview
            Load_dgvDMHang();
        }

        private void Load_dgvDMHang(string? nccId = null)
        {
            dgvDMHang.Rows.Clear();
            _hangList.Clear();
            var hangItems = _hangService.GetAll();
            if (!string.IsNullOrEmpty(nccId))
                hangItems = hangItems.Where(h => h.MaNcc == nccId).ToList();
            _hangList.AddRange(hangItems);
            foreach (var h in hangItems)
            {
                dgvDMHang.Rows.Add(h.MaHang, h.TenHang, h.MaLoai, h.PhanKhoi, h.MaMau, h.SoLuong, h.DonGiaNhap);
            }
        }

        private void TongTien()
        {
            decimal tongTien = _chonList.Sum(x => x.ThanhTien);
            txtTongTien.Text = tongTien.ToString("N0");
        }

        //----------------------------------//
        #region DataGridView_CellClick
        private void dgvDMHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvDMHang.Rows[e.RowIndex];
                var maHangObj = row.Cells["MaHang"].Value;
                string maHang = maHangObj?.ToString() ?? string.Empty;
                if (!string.IsNullOrEmpty(maHang))
                    Application.Helpers.ImageHelper.ShowImageByMaHang(pictureBox1, maHang);
                DMHang_selectedRow = row;
                txtSoLuong.Enabled = true;
                btnTang.Enabled = true;
                btnGiam.Enabled = false;
                btnThemSP.Enabled = true;
                txtSoLuong.Text = "1";
            }
            else
            {
                DMHang_selectedRow = null;
                txtSoLuong.Enabled = false;
            }
        }
        private void dgvDMChon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DMChon_selectedRow = dgvDMChon.Rows[e.RowIndex];
            if (e.RowIndex >= 0 && cbNCC.SelectedIndex != 0)
            {
                var row = dgvDMChon.Rows[e.RowIndex];
                var maHangObj = row.Cells["MaHang"].Value;
                string maHang = maHangObj?.ToString() ?? string.Empty;
                if (!string.IsNullOrEmpty(maHang))
                    Application.Helpers.ImageHelper.ShowImageByMaHang(pictureBox1, maHang);
                DMChon_selectedRow = row;
                btnXoaSP.Enabled = true;
                btnSuaSoLuong.Enabled = true;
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
        #region button_Click
        private void btnGiam_Click(object sender, EventArgs e)
        {
            int sl = int.TryParse(txtSoLuong.Text, out sl) ? sl : 1;

            if (sl > 1)
            {
                sl--;
                txtSoLuong.Text = sl.ToString();
            }
            btnGiam.Enabled = sl > 1;
        }

        private void btnTang_Click(object sender, EventArgs e)
        {
            int sl = int.TryParse(txtSoLuong.Text, out sl) ? sl : 1;
            sl++;
            txtSoLuong.Text = sl.ToString();
            btnGiam.Enabled = sl > 1;
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            int sl;
            if (!int.TryParse(txtSoLuong.Text, out sl) || sl <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }
            if (cbNCC.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbNCC.Focus();
                return;
            }
            if (DMHang_selectedRow != null)
            {
                var maHangObj = DMHang_selectedRow.Cells["MaHang"].Value;
                string maHang = maHangObj?.ToString() ?? string.Empty;
                if (string.IsNullOrEmpty(maHang)) return;
                var hang = _hangList.FirstOrDefault(h => h.MaHang == maHang);
                if (hang == null) return;
                decimal donGiaNhap = hang.DonGiaNhap;
                decimal thanhTien = sl * donGiaNhap;
                var ct = _chonList.FirstOrDefault(x => x.MaHang == maHang);
                if (ct != null)
                {
                    ct.SoLuong += sl;
                    ct.ThanhTien = ct.SoLuong * ct.DonGia;
                }
                else
                {
                    _chonList.Add(new Domain.Entities.ChiTietHDN {
                        MaHDN = txtMaHDN.Text,
                        MaHang = maHang,
                        SoLuong = sl,
                        DonGia = donGiaNhap,
                        ThanhTien = thanhTien
                    });
                }
                ReloadDMChon();
            }
            txtSoLuong.Text = "";
            txtSoLuong.Enabled = false;
            btnTang.Enabled = false;
            btnGiam.Enabled = false;
            TongTien();
        }

        private void btnSuaSoLuong_Click(object sender, EventArgs e)
        {
            if (DMChon_selectedRow == null) return;
            var maHangObj = DMChon_selectedRow?.Cells["MaHang"].Value;
            string maHang = maHangObj?.ToString() ?? string.Empty;
            var ct = _chonList.FirstOrDefault(x => x.MaHang == maHang);
            if (ct == null) return;
            frmSuaSLN f = new frmSuaSLN(ct.SoLuong);
            if (f.ShowDialog() == DialogResult.OK)
            {
                ct.SoLuong = f.SoLuongMoi;
                ct.ThanhTien = ct.SoLuong * ct.DonGia;
                ReloadDMChon();
                TongTien();
            }
            btnXoaSP.Enabled = false;
            btnSuaSoLuong.Enabled = false;
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            if (DMChon_selectedRow != null)
            {
                var maHangObj = DMChon_selectedRow?.Cells["MaHang"].Value;
                string maHang = maHangObj?.ToString() ?? string.Empty;
                if (string.IsNullOrEmpty(maHang)) return;
                var ct = _chonList.FirstOrDefault(x => x.MaHang == maHang);
                if (ct != null) _chonList.Remove(ct);
                ReloadDMChon();
                DMChon_selectedRow = null;
                btnXoaSP.Enabled = false;
                btnSuaSoLuong.Enabled = false;
            }
            TongTien();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbNV.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtMaNCC.Text))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbNCC.Focus();
                return;
            }
            if (_chonList.Count == 0)
            {
                MessageBox.Show("Chưa có sản phẩm nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thanh toán không?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.Cancel)
                return;

            // Lưu hóa đơn nhập
            var hdn = new Domain.Entities.HDN
            {
                MaHDN = txtMaHDN.Text,
                MaNV = txtMaNV.Text,
                MaNCC = txtMaNCC.Text,
                NgayNhap = DateTime.Now,
                TongTien = _chonList.Sum(x => x.ThanhTien)
            };
            _hdnService.InsertHDN(hdn);
            // Lưu chi tiết hóa đơn nhập
            foreach (var ct in _chonList)
            {
                _hdnService.InsertChiTiet(ct);
                // Cập nhật số lượng hàng
                var hang = _hangList.FirstOrDefault(h => h.MaHang == ct.MaHang);
                if (hang != null)
                {
                    var updated = new Domain.Entities.Hang(
                        hang.MaHang, hang.TenHang, hang.MaLoai, hang.MaHangSX, hang.MaMau, hang.NamSX, hang.MaPhanh, hang.PhanKhoi, hang.DungTichBinhXang, hang.MaNuocSX, hang.SoLuong + ct.SoLuong, hang.DonGiaNhap, hang.DonGiaBan, hang.ThoiGianBaoHanh, hang.MaNcc
                    );
                    _hangService.Update(updated);
                }
            }
            // Load lại dữ liệu cho dgvDMHang
            Load_dgvDMHang();
            // Reset lại dgvDMChon
            _chonList.Clear();
            ReloadDMChon();
            // Reset lại các textbox
            txtMaHDN.Text = Application.Helpers.CodeHelper.TaoMaHDN();
            txtMaNV.Text = "";
            txtMaNCC.Text = "";
            txtTongTien.Text = "";
            txtSoLuong.Text = "";
            // Reset lại các button
            btnGiam.Enabled = false;
            btnTang.Enabled = false;
            btnThemSP.Enabled = false;
            btnSuaSoLuong.Enabled = false;
            btnXoaSP.Enabled = false;
            // Reset lại các combobox
            cbNV.SelectedIndex = -1;
            cbNCC.SelectedIndex = -1;
            // Hiển thị thông báo thành công
            MessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        #endregion
        //----------------------------------//
        #region SelectedIndexChanged
        private void cbNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbNV.SelectedValue != null)
                txtMaNV.Text = cbNV.SelectedValue.ToString();
        }

        private void cbNCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbNCC.SelectedValue != null)
                txtMaNCC.Text = cbNCC.SelectedValue.ToString();

            if (cbNCC.SelectedIndex < 0)
            {
                btnThemSP.Enabled = false;
            }
            else
            {
                if (_chonList.Count > 0)
                {
                    DialogResult result = MessageBox.Show(
                        "Việc đổi nhà cung cấp sẽ xóa toàn bộ hàng đã chọn. Bạn có chắc không?",
                        "Xác nhận đổi nhà cung cấp",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        _chonList.Clear();
                        ReloadDMChon();
                    }
                    else
                    {
                        return;
                    }
                }
                string? nccId = cbNCC.SelectedValue?.ToString();
                Load_dgvDMHang(nccId);
            }
        }

        // Helper: reload DMChon grid from _chonList
        private void ReloadDMChon()
        {
            dgvDMChon.Rows.Clear();
            foreach (var ct in _chonList)
            {
                var hang = _hangList.FirstOrDefault(h => h.MaHang == ct.MaHang);
                dgvDMChon.Rows.Add(
                    ct.MaHang,
                    hang?.TenHang ?? "",
                    hang?.MaLoai ?? "",
                    hang?.PhanKhoi ?? 0,
                    hang?.MaMau ?? "",
                    ct.SoLuong,
                    ct.DonGia,
                    ct.ThanhTien
                );
            }
        }
        #endregion
    }
}
