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
using Quan_ly_ban_xe_may_2025.Functions;
using Quan_ly_ban_xe_may_2025.Views.FormBan;

namespace Quan_ly_ban_xe_may_2025.Views
{
    public partial class UsNhapHang : UserControl
    {
        public UsNhapHang()
        {
            InitializeComponent();
        }

        DataTable dtDMHang = new DataTable();
        DataTable dtDMChon = new DataTable();
        DataTable dtNCC = new DataTable();
        DataTable dtNV = new DataTable();
        SqlFunctions sqlFunctions = new SqlFunctions();
        string selectDMHang = "SELECT MaHang, TenHang, c.TenLoai, PhanKhoi, b.TenMau, SoLuong, DonGiaNhap " +
            "FROM tblDMHang a JOIN tblMauSac b ON a.MaMau = b.MaMau JOIN tblTheLoai c ON a.MaLoai = c.MaLoai";
        string selectNCC = "SELECT MaNCC, TenNCC FROM tblNhaCungCap";
        string selectNV = "SELECT MaNV, TenNV FROM tblNhanVien";
        private DataGridViewRow DMHang_selectedRow = null;// Hàng đã chọn dgvDMHang
        private DataGridViewRow DMChon_selectedRow = null;// Hàng đã chọn dgvDMChon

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
            txtMaHDN.Text = SqlFunctions.TaoMaHDN();
            txtTongTien.Text = "";

            // setup combobox
            sqlFunctions.loadComboBox(dtNCC, cbNCC, selectNCC, "MaNCC", "TenNCC");
            sqlFunctions.loadComboBox(dtNV, cbNV, selectNV, "MaNV", "TenNV");

            // setup datagridview
            Load_dgvDMHang(selectDMHang);
        }  

        private void Load_dgvDMHang(string query)
        {
            DataTable dt = new DataTable();
            sqlFunctions.LoadDataGridView(dt, dgvDMHang, query);
            dgvDMHang.Columns[0].HeaderText = "Mã hàng";
            dgvDMHang.Columns[1].HeaderText = "Tên hàng";
            dgvDMHang.Columns[2].HeaderText = "Thể loại";
            dgvDMHang.Columns[3].HeaderText = "Phân khối";
            dgvDMHang.Columns[4].HeaderText = "Màu sắc";
            dgvDMHang.Columns[5].HeaderText = "Số lượng";
            dgvDMHang.Columns[6].HeaderText = "Đơn giá nhập";
        }

        private void TongTien()
        {
            decimal tongTien = 0;

            foreach (DataGridViewRow row in dgvDMChon.Rows)
            {
                if (row.IsNewRow) continue;

                decimal thanhTien = 0;
                decimal.TryParse(row.Cells["ThanhTien"].Value?.ToString(), out thanhTien);

                tongTien += thanhTien;
            }

            txtTongTien.Text = tongTien.ToString("N0"); // Định dạng hiển thị 1,000,000
        }

        //----------------------------------//
        #region DataGridView_CellClick
        private void dgvDMHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string maHang = dgvDMHang.Rows[e.RowIndex].Cells["MaHang"].Value.ToString();
                SqlFunctions.HienThiAnhTheoMaHang(pictureBox1, maHang);
                DMHang_selectedRow = dgvDMHang.Rows[e.RowIndex];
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
                string maHang = dgvDMChon.Rows[e.RowIndex].Cells["MaHang"].Value.ToString();
                SqlFunctions.HienThiAnhTheoMaHang(pictureBox1, maHang);
                DMChon_selectedRow = dgvDMChon.Rows[e.RowIndex];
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
            if(cbNCC.SelectedIndex == 0)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbNCC.Focus();
                return;
            }
            if (DMHang_selectedRow != null)
            {
                string maHang = DMHang_selectedRow.Cells["MaHang"].Value.ToString();
                string tenHang = DMHang_selectedRow.Cells["TenHang"].Value.ToString();
                string theLoai = DMHang_selectedRow.Cells["TenLoai"].Value.ToString();
                string phanKhoi = DMHang_selectedRow.Cells["PhanKhoi"].Value.ToString();
                string mauSac = DMHang_selectedRow.Cells["TenMau"].Value.ToString();
                decimal donGiaNhap = Convert.ToDecimal(DMHang_selectedRow.Cells["DonGiaNhap"].Value);
                decimal thanhTien = sl * donGiaNhap;
                // Kiểm tra xem sản phẩm đã có trong danh sách chọn chưa
                foreach (DataGridViewRow row in dgvDMChon.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (row.Cells["MaHang"].Value.ToString() == maHang)
                    {
                        int soLuongCu = Convert.ToInt32(row.Cells["SL"].Value);
                        row.Cells["SL"].Value = soLuongCu + sl;
                        row.Cells["ThanhTien"].Value = (soLuongCu + sl) * donGiaNhap;
                        TongTien();
                        return;
                    }
                }
                // Nếu chưa có, thêm sản phẩm vào danh sách chọn
                dgvDMChon.Rows.Add(maHang, tenHang, theLoai, phanKhoi, mauSac, sl, donGiaNhap, thanhTien);
            }
            // Reset txtSoLuong
            txtSoLuong.Text = "";
            // Reset button
            txtSoLuong.Enabled = false;
            btnTang.Enabled = false;
            btnGiam.Enabled = false;
            TongTien();
        }

        private void btnSuaSoLuong_Click(object sender, EventArgs e)
        {
            int SoLuongChon = Convert.ToInt32(DMChon_selectedRow.Cells["SL"].Value);
            frmSuaSLN f = new frmSuaSLN(SoLuongChon);
            if (f.ShowDialog() == DialogResult.OK)
            {
                DMChon_selectedRow.Cells["SL"].Value = f.SoLuongMoi;
            }
            // Setup button
            btnXoaSP.Enabled = false;
            btnSuaSoLuong.Enabled = false;
            TongTien();
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            if (DMChon_selectedRow != null)
            {
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này không?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result == DialogResult.OK)
                {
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
            if (dgvDMChon.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có sản phẩm nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thanh toán không?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.Cancel)
                return;
            //Lưu hóa đơn nhập
            string maHDN = txtMaHDN.Text;
            string maNV = txtMaNV.Text;
            string maNCC = txtMaNCC.Text;
            string ngayNhap = DateTime.Now.ToString("yyyy-MM-dd");
            Decimal tongTien = Convert.ToDecimal(txtTongTien.Text);
            string insertHDN = $"INSERT INTO tblHoaDonNhap (MaHDN, MaNV, NgayNhap, MaNCC, TongTien) VALUES ('{maHDN}', '{maNV}', '{ngayNhap}', '{maNCC}', {tongTien})";
            sqlFunctions.QueryDatabase(insertHDN);
            //Lưu chi tiết hóa đơn nhập
            foreach (DataGridViewRow row in dgvDMChon.Rows)
            {
                if (row.IsNewRow) continue;
                string maHang = row.Cells["MaHang"].Value.ToString();
                int soLuong = Convert.ToInt32(row.Cells["SL"].Value);
                decimal donGiaNhap = Convert.ToDecimal(row.Cells["DonGiaNhap"].Value);
                decimal thanhTien = Convert.ToDecimal(row.Cells["ThanhTien"].Value);
                string insertCTHDN = $"INSERT INTO tblChiTietHDN (MaHDN, MaHang, SoLuong, DonGia, ThanhTien) VALUES ('{maHDN}', '{maHang}', {soLuong}, {donGiaNhap}, {thanhTien})";
                sqlFunctions.QueryDatabase(insertCTHDN);
            }
            //Cập nhật lại số lượng hàng trong tblDMHang
            foreach (DataGridViewRow row in dgvDMChon.Rows)
            {
                if (row.IsNewRow) continue;
                string maHang = row.Cells["MaHang"].Value.ToString();
                int soLuong = Convert.ToInt32(row.Cells["SL"].Value);
                string updateDMHang = $"UPDATE tblDMHang SET SoLuong = SoLuong + {soLuong} WHERE MaHang = '{maHang}'";
                sqlFunctions.QueryDatabase(updateDMHang);
            }
            // Load lại dữ liệu cho dgvDMHang
            sqlFunctions.LoadDataGridView(dtDMHang, dgvDMHang, selectDMHang);
            // Reset lại dgvDMChon
            dgvDMChon.Rows.Clear();
            // Reset lại các textbox
            txtMaHDN.Text = SqlFunctions.TaoMaHDN();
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

            if (cbNCC.SelectedIndex == 0)
            {
                btnThemSP.Enabled = false;
            }
            else
            {
                // Nếu dgvDMChon đang có dữ liệu thì xóa
                if (dgvDMChon.Rows.Count >= 0)
                {
                    DialogResult result = MessageBox.Show(
                        "Việc đổi nhà cung cấp sẽ xóa toàn bộ hàng đã chọn. Bạn có chắc không?",
                        "Xác nhận đổi nhà cung cấp",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        dgvDMChon.Rows.Clear();
                    }
                    else
                    {
                        return;
                    }
                }

                string NCC = cbNCC.SelectedValue.ToString();
                string selectTheoNCC = $"SELECT MaHang, TenHang, c.TenLoai, PhanKhoi, b.TenMau, SoLuong, DonGiaNhap " +
                    "FROM tblDMHang a JOIN tblMauSac b ON a.MaMau = b.MaMau JOIN tblTheLoai c ON a.MaLoai = c.MaLoai " +
                    $"WHERE a.MaNCC = '{NCC}'";
                Load_dgvDMHang(selectTheoNCC);
            }
        }
        #endregion
    }
}
