using System;
using System.ComponentModel;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Application.Services;

namespace Quan_ly_ban_xe_may_2025.Views
{
    public partial class UsHDN : UserControl
    {
        private readonly HDNService _hdnService = new HDNService();

        private BindingList<HDN> _dsHDN = new BindingList<HDN>();
        private BindingList<ChiTietHDN> _dsCT = new BindingList<ChiTietHDN>();

        private string _currentMaHDN = "";

        public UsHDN()
        {
            InitializeComponent();
        }

        // ========================= LOAD =========================
        private void UsHDN_Load(object sender, EventArgs e)
        {
            LoadHDN();
            SetViewMode();
        }

        private void LoadHDN()
        {
            _dsHDN = new BindingList<HDN>(_hdnService.GetAllHDN());
            dgvHDN.DataSource = _dsHDN;
        }

        private void LoadChiTiet(string maHDN)
        {
            _dsCT = new BindingList<ChiTietHDN>(_hdnService.GetChiTietByHDN(maHDN));
            dgvChiTietHDN.DataSource = _dsCT;
        }

        // ========================= UI STATE =========================
        private void SetViewMode()
        {
            btnLuu.Visible = false;
            btnHuy.Visible = false;

            btnSua.Enabled = true;
            btnXoa.Enabled = true;

            dgvHDN.Enabled = true;

            txtSoLuong.ReadOnly = true;
            txtDonGiaNhap.ReadOnly = true;

            cbNV.Enabled = false;
            cbNCC.Enabled = false;
            cbMaHang.Enabled = false;
        }

        private void SetEditMode()
        {
            btnLuu.Visible = true;
            btnHuy.Visible = true;

            btnSua.Enabled = false;
            btnXoa.Enabled = false;

            dgvHDN.Enabled = false;

            txtSoLuong.ReadOnly = false;
            txtDonGiaNhap.ReadOnly = false;

            cbNV.Enabled = true;
            cbNCC.Enabled = true;
            cbMaHang.Enabled = true;
        }

        // ========================= SELECT =========================
        private void dgvHDN_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvHDN.Rows[e.RowIndex];

            _currentMaHDN = row.Cells[0].Value.ToString();

            txtMaHDN.Text = _currentMaHDN;
            txtTongTien.Text = row.Cells[4].Value.ToString();

            cbNV.SelectedValue = row.Cells[1].Value.ToString();
            cbNCC.SelectedValue = row.Cells[2].Value.ToString();

            LoadChiTiet(_currentMaHDN);
        }

        private void dgvChiTietHDN_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvChiTietHDN.Rows[e.RowIndex];

            cbMaHang.SelectedValue = row.Cells[1].Value.ToString();
            txtSoLuong.Text = row.Cells[2].Value.ToString();
            txtDonGiaNhap.Text = row.Cells[3].Value.ToString();
            txtThanhTien.Text = row.Cells[4].Value.ToString();
        }

        // ========================= ADD / UPDATE HDN =========================
        private void btnLuu_Click(object sender, EventArgs e)
        {
            var hdn = new HDN
            {
                MaHDN = txtMaHDN.Text.Trim(),
                MaNV = cbNV.SelectedValue?.ToString(),
                MaNCC = cbNCC.SelectedValue?.ToString(),
                NgayNhap = DateTime.Now,
                TongTien = ParseDecimal(txtTongTien.Text)
            };

            int result;

            if (string.IsNullOrEmpty(_currentMaHDN))
                result = _hdnService.InsertHDN(hdn);
            else
                result = _hdnService.UpdateHDN(hdn);

            if (result > 0)
            {
                MessageBox.Show("Lưu thành công!");
                LoadHDN();
                SetViewMode();
            }
            else
            {
                MessageBox.Show("Lưu thất bại!");
            }
        }

        // ========================= DELETE =========================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentMaHDN))
            {
                MessageBox.Show("Chọn hóa đơn!");
                return;
            }

            var confirm = MessageBox.Show("Xóa hóa đơn?", "Confirm", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.No) return;

            int res = _hdnService.DeleteHDN(_currentMaHDN);

            if (res > 0)
            {
                MessageBox.Show("Xóa thành công!");
                LoadHDN();
            }
            else
            {
                MessageBox.Show("Xóa thất bại!");
            }
        }

        // ========================= CHI TIẾT =========================
        private void btnThemCT_Click(object sender, EventArgs e)
        {
            var ct = BuildChiTiet();

            int res = _hdnService.InsertChiTiet(ct);

            if (res > 0)
            {
                UpdateTongTien();
                LoadChiTiet(_currentMaHDN);
                LoadHDN();
            }
        }

        private void btnSuaCT_Click(object sender, EventArgs e)
        {
            var ct = BuildChiTiet();

            int res = _hdnService.UpdateChiTiet(ct);

            if (res > 0)
            {
                UpdateTongTien();
                LoadChiTiet(_currentMaHDN);
                LoadHDN();
            }
        }

        private void btnXoaCT_Click(object sender, EventArgs e)
        {
            string maHang = cbMaHang.SelectedValue?.ToString();

            int res = _hdnService.DeleteChiTiet(_currentMaHDN, maHang);

            if (res > 0)
            {
                UpdateTongTien();
                LoadChiTiet(_currentMaHDN);
                LoadHDN();
            }
        }

        private ChiTietHDN BuildChiTiet()
        {
            int soLuong = ParseInt(txtSoLuong.Text);
            decimal donGia = ParseDecimal(txtDonGiaNhap.Text);

            return new ChiTietHDN
            {
                MaHDN = _currentMaHDN,
                MaHang = cbMaHang.SelectedValue?.ToString(),
                SoLuong = soLuong,
                DonGia = donGia,
                ThanhTien = soLuong * donGia
            };
        }

        private void UpdateTongTien()
        {
            var tong = _hdnService.TinhTongTien(_currentMaHDN);

            var hdn = _hdnService.GetById(_currentMaHDN);
            if (hdn != null)
            {
                hdn.TongTien = tong;
                _hdnService.UpdateHDN(hdn);
            }
        }

        // ========================= EDIT MODE =========================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentMaHDN))
            {
                MessageBox.Show("Chọn hóa đơn!");
                return;
            }

            SetEditMode();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            SetViewMode();
        }

        // ========================= HELPER =========================
        private int ParseInt(string input)
        {
            int.TryParse(input.Replace(",", ""), out int result);
            return result;
        }

        private decimal ParseDecimal(string input)
        {
            decimal.TryParse(input.Replace(",", ""), out decimal result);
            return result;
        }
    }
}