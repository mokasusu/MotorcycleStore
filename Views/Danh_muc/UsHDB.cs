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
using Quan_ly_ban_xe_may_2025.Views.FormBan;
using Quan_ly_ban_xe_may_2025.Functions;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using System.Collections;
using System.Reflection.Metadata;

namespace Quan_ly_ban_xe_may_2025.Views
{
    public partial class UsHDB : UserControl
    {
        public UsHDB()
        {
            InitializeComponent();
        }
        DataTable dtNV = new DataTable();
        DataTable dtKH = new DataTable();
        DataTable dtMaHDB = new DataTable();
        SqlFunctions sqlFunctions = new SqlFunctions();
        DataGridViewRow HDB_selectedRow = null;
        DataGridViewRow ChiTietHDB_selectedRow = null;
        string select = "SELECT MaHDB, a.MaNV, b.TenNV, a.MaKhach, c.TenKhach, NgayBan, Thue, TongTien FROM tblHoaDonBan a JOIN tblNhanVien b ON a.MaNV = b.MaNV JOIN tblKhachHang c On a.MaKhach = c.MaKhach";

        public void UsHDB_Load(object sender, EventArgs e)
        {
            Load_dgvHDB(select);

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
            string selectNV = "SELECT MaNV, TenNV FROM tblNhanVien";
            sqlFunctions.loadComboBox(dtNV, cbNV, selectNV, "MaNv", "TenNV");
            string selectKH = "SELECT MaKhach, TenKhach FROM tblKhachHang";
            sqlFunctions.loadComboBox(dtKH, cbKH, selectKH, "MaKhach", "TenKhach");
            cbTimkiem.Items.Add(new { Value = 0, Text = "Tất cả" });
            cbTimkiem.Items.Add(new { Value = 1, Text = "Mã HDB" });
            cbTimkiem.Items.Add(new { Value = 2, Text = "Nhân viên" });
            cbTimkiem.Items.Add(new { Value = 3, Text = "Khách hàng" });
            cbTimkiem.Items.Add(new { Value = 4, Text = "Ngày bán" });
            cbTimkiem.DisplayMember = "Text";
            cbTimkiem.SelectedIndex = 0;
        }
        //----------------------------------//
        #region Tính lại tiền khi sửa
        // Hàm lấy tổng thành tiền các mặt hàng khác (ngoại trừ mặt hàng đang sửa)
        private decimal TinhTongTienNgoaiTruMatHangDangSua(string maHDB, string maHangDangSua)
        {
            string selectTongTienKhac = $@"SELECT SUM(SoLuong * DonGiaBan - GiamGia) FROM tblChiTietHDB WHERE MaHDB = '{maHDB}' AND MaHang <> '{maHangDangSua}'";

            object result = sqlFunctions.SelectDatabase(selectTongTienKhac);

            if (result != null && result != DBNull.Value)
            {
                return Convert.ToDecimal(result);
            }
            return 0m;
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
                SqlFunctions.HienThiAnhTheoMaHang(pictureBox1, maHang, "ProductImages");
                string maHDB = txtMaHDB.Text.Trim();

                if (!string.IsNullOrEmpty(maHang) && !string.IsNullOrEmpty(maHDB))
                {
                    string sqlSelect = $"SELECT DonGiaBan, SoLuong, GiamGia, ThanhTien FROM tblChiTietHDB WHERE MaHang = '{maHang}' AND MaHDB = '{maHDB}'";
                    DataTable dt = SqlFunctions.GetDataToTable(sqlSelect);
                    if (dt.Rows.Count > 0)
                    {
                        txtDonGiaBan.Text = dt.Rows[0]["DonGiaBan"].ToString();
                        txtSoLuong.Text = dt.Rows[0]["SoLuong"].ToString();
                        txtGiamGia.Text = dt.Rows[0]["GiamGia"].ToString();
                        txtThanhTien.Text = dt.Rows[0]["ThanhTien"].ToString();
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
            if (cbTimkiem.SelectedItem == null) return;

            dynamic selectedItem = cbTimkiem.SelectedItem;
            int selectedValue = selectedItem.Value;

            string keyword = txtTimkiem.Text.Trim();
            string where = "";

            if (string.IsNullOrEmpty(keyword))
            {
                // Nếu không có từ khóa thì load dữ liệu gốc
                Load_dgvHDB(select); // select là câu sql gốc bạn có
                return;
            }

            switch (selectedValue)
            {
                case 1: // Mã HDB
                    where = $"WHERE MaHDB LIKE '%{keyword}%'";
                    break;
                case 2: // Nhân viên
                    where = $"WHERE b.TenNV LIKE N'%{keyword}%'";
                    break;
                case 3: // Khách hàng
                    where = $"WHERE c.TenKhach LIKE N'%{keyword}%'";
                    break;
                case 4: // Ngày bán (tìm theo chuỗi ngày)
                    where = $"WHERE CONVERT(nvarchar, NgayBan, 103) LIKE '%{keyword}%'";
                    break;
                default: // Tất cả
                    where = $@"
                WHERE MaHDB LIKE '%{keyword}%' 
                OR b.TenNV LIKE N'%{keyword}%'
                OR c.TenKhach LIKE N'%{keyword}%'
                OR CONVERT(nvarchar, NgayBan, 103) LIKE '%{keyword}%'
                OR CAST(TongTien AS nvarchar) LIKE '%{keyword}%'";
                    break;
            }

            string sql = $@"{select} {where}";
            Load_dgvHDB(sql);
        }


        #endregion
        //----------------------------------//
        #region LoadDataGirdView
        public void Load_dgvHDB(string select)
        {
            DataTable dtHDB = new DataTable();
            sqlFunctions.LoadDataGridView(dtHDB, dgvHDB, select);
            dgvHDB.Columns[0].HeaderText = "Mã HDB";
            dgvHDB.Columns[1].Visible = false;
            dgvHDB.Columns[2].HeaderText = "Tên NV";
            dgvHDB.Columns[3].Visible = false;
            dgvHDB.Columns[4].HeaderText = "Tên KH";
            dgvHDB.Columns[5].HeaderText = "Ngày Bán";
            dgvHDB.Columns[6].HeaderText = "Thuế";
            dgvHDB.Columns[7].HeaderText = "Tổng tiền";
            dgvHDB.Columns[7].DefaultCellStyle.Format = "N0";
            dgvHDB.AllowUserToAddRows = false;
        }
        public void Load_dgvCTHDB(string maHDB)
        {
            string selectMaHDB = "SELECT MaHDB, MaHang, DonGiaBan, SoLUong, GiamGia, ThanhTien FROM tblChiTietHDB WHERE MaHDB = '" + maHDB + "'";
            DataTable dtChiTietHDB = new DataTable();
            sqlFunctions.LoadDataGridView(dtChiTietHDB, dgvChiTietHDB, selectMaHDB);
            dgvChiTietHDB.Columns[0].HeaderText = "Mã HDB";
            dgvChiTietHDB.Columns[1].HeaderText = "Mã Hàng";
            dgvChiTietHDB.Columns[2].HeaderText = "Đơn Giá Bán";
            dgvChiTietHDB.Columns[2].DefaultCellStyle.Format = "N0";
            dgvChiTietHDB.Columns[3].HeaderText = "Số Lượng";
            dgvChiTietHDB.Columns[4].HeaderText = "Giảm Giá";
            dgvChiTietHDB.Columns[4].DefaultCellStyle.Format = "N0";
            dgvChiTietHDB.Columns[5].HeaderText = "Thành Tiền";
            dgvChiTietHDB.Columns[5].DefaultCellStyle.Format = "N0";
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

                // Load danh sách mã hàng trong hóa đơn
                cbMaHang.Enabled = true;
                string selectMaHang = "SELECT a.MaHang, b.TenHang FROM tblChiTietHDB a JOIN tblDMhang b ON a.MaHang = b.MaHang WHERE MaHDB = @maHDB";
                DataTable dtHangMua = new DataTable();
                sqlFunctions.loadComboBox(dtHangMua, cbMaHang, selectMaHang.Replace("@maHDB", "'" + maHDB + "'"), "MaHang", "TenHang");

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
                SqlFunctions.HienThiAnhTheoMaHang(pictureBox1, maHang, "ProductImages");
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

            // Trường hợp cbMaHang là None
            if (cbMaHang.SelectedIndex == 0)
            {
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa toàn bộ hóa đơn này không?", "Xác nhận", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    // Lấy toàn bộ mặt hàng và số lượng trong hóa đơn
                    string sqlGetChiTiet = $"SELECT MaHang, SoLuong FROM tblChiTietHDB WHERE MaHDB = '{maHDB}'";
                    DataTable dtChiTiet = SqlFunctions.GetDataToTable(sqlGetChiTiet);

                    // Cộng số lượng vào tblDMHang
                    foreach (DataRow row in dtChiTiet.Rows)
                    {
                        string maHangXoa = row["MaHang"].ToString();
                        int soLuongXoa = Convert.ToInt32(row["SoLuong"]);
                        string sqlUpdateSoLuong = $"UPDATE tblDMHang SET SoLuong = SoLuong + {soLuongXoa} WHERE MaHang = '{maHangXoa}'";
                        sqlFunctions.QueryDatabase(sqlUpdateSoLuong);
                    }

                    // Xóa ChiTietHDB
                    sqlFunctions.QueryDatabase($"DELETE FROM tblChiTietHDB WHERE MaHDB = '{maHDB}'");
                    // Xóa HDB
                    sqlFunctions.QueryDatabase($"DELETE FROM tblHoaDonBan WHERE MaHDB = '{maHDB}'");

                    txtMaHDB.Clear();

                    MessageBox.Show("Xóa thành công!");
                    Load_dgvHDB(select);
                    return;
                }
            }

            // Trường hợp cbMaHang khác None
            if (cbMaHang.SelectedIndex != 0 && !string.IsNullOrEmpty(maHang))
            {
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa mặt hàng này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    // Xóa mặt hàng khỏi chi tiết hóa đơn
                    string sqlDelete = $"DELETE FROM tblChiTietHDB WHERE MaHDB = '{maHDB}' AND MaHang = '{maHang}'";
                    sqlFunctions.QueryDatabase(sqlDelete);

                    // Tính lại tổng tiền
                    string sqlTinhTong = $"SELECT SUM(ThanhTien) FROM tblChiTietHDB WHERE MaHDB = '{maHDB}'";
                    DataTable dtTong = SqlFunctions.GetDataToTable(sqlTinhTong);
                    decimal tongTien = 0;
                    if (dtTong.Rows.Count > 0 && dtTong.Rows[0][0] != DBNull.Value)
                    {
                        tongTien = Convert.ToDecimal(dtTong.Rows[0][0]);
                    }

                    // Cập nhật tổng tiền vào tblHoaDonBan
                    string sqlUpdate = $"UPDATE tblHoaDonBan SET TongTien = {tongTien} WHERE MaHDB = '{maHDB}'";
                    sqlFunctions.QueryDatabase(sqlUpdate);

                    // Kiểm tra còn mặt hàng không
                    string sqlCheck = $"SELECT COUNT(*) FROM tblChiTietHDB WHERE MaHDB = '{maHDB}'";
                    DataTable dtCheck = SqlFunctions.GetDataToTable(sqlCheck);
                    int count = 0;
                    if (dtCheck.Rows.Count > 0)
                    {
                        count = Convert.ToInt32(dtCheck.Rows[0][0]);
                    }

                    if (count == 0)
                    {
                        //Cộng số lượng hàng đã xóa vào tblDMHang
                        string sqlGetSoLuong = $"SELECT SoLuong FROM tblChiTietHDB WHERE MaHDB = '{maHDB}' AND MaHang = '{maHang}'";
                        DataTable dtSoLuong = SqlFunctions.GetDataToTable(sqlGetSoLuong);
                        int soLuongXoa = 0;
                        if (dtSoLuong.Rows.Count > 0)
                        {
                            soLuongXoa = Convert.ToInt32(dtSoLuong.Rows[0][0]);
                        }

                        string sqlUpdateSoLuong = $"UPDATE tblDMHang SET SoLuong = SoLuong + {soLuongXoa} WHERE MaHang = '{maHang}'";
                        sqlFunctions.QueryDatabase(sqlUpdateSoLuong);

                        // Xóa luôn hóa đơn bán nếu hết mặt hàng
                        string sqlDeleteHDB = $"DELETE FROM tblHoaDonBan WHERE MaHDB = '{maHDB}'";
                        sqlFunctions.QueryDatabase(sqlDeleteHDB);
                        MessageBox.Show("Xóa thành công!");

                        // Refresh dgvChiTietHDB
                        Load_dgvCTHDB(maHDB);
                        // Refresh dgvHDB
                        Load_dgvHDB(select);
                    }
                    else
                    {
                        // Refresh dgvCTHDB
                        Load_dgvCTHDB(maHDB);
                        // Refresh dgvHDB
                        Load_dgvHDB(select);

                        cbMaHang.SelectedIndex = 0;

                        MessageBox.Show("Xóa thành công!");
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
            string sql = $"SELECT MaHDB, MaNV, MaKhach, NgayBan, Thue, TongTien FROM tblHoaDonBan WHERE MaHDB = '{maHDB}'";
            DataTable dt = SqlFunctions.GetDataToTable(sql);

            if (dt.Rows.Count > 0)
            {
                // Gán dữ liệu lên control
                txtMaHDB.Text = dt.Rows[0]["MaHDB"].ToString();
                cbNV.SelectedValue = dt.Rows[0]["MaNV"].ToString();
                cbKH.SelectedValue = dt.Rows[0]["MaKhach"].ToString();
                txtThue.Text = dt.Rows[0]["Thue"].ToString();
                txtTongTien.Text = dt.Rows[0]["TongTien"].ToString();
                cbMaHang.SelectedIndex = 0;

                // Refresh DataGridView
                Load_dgvHDB(select);
            }
        }

        // Refresh dữ liệu lên control nếu sửa chi tiết hóa đơn
        private void Load2(string maHDB, string maHang)
        {
            Load1(maHDB);
            string sql = $"SELECT * FROM tblChiTietHDB WHERE MaHDB = '{maHDB}' AND MaHang = '{maHang}'";
            DataTable dt = SqlFunctions.GetDataToTable(sql);

            if (dt.Rows.Count > 0)
            {
                // Gán dữ liệu lên control
                txtDonGiaBan.Text = dt.Rows[0]["DonGiaBan"].ToString();
                txtSoLuong.Text = dt.Rows[0]["SoLuong"].ToString();
                txtGiamGia.Text = dt.Rows[0]["GiamGia"].ToString();
                txtThanhTien.Text = dt.Rows[0]["ThanhTien"].ToString();

                // Refresh DataGridView
                Load_dgvCTHDB(maHDB);
            }
        }
        private void btnExcel_Click(object sender, EventArgs e)
        {
            string selectHDB = "SELECT * FROM tblHoaDonBan";
            DataTable dtHDB = SqlFunctions.GetDataToTable(selectHDB);
            string selectCTHDB = "SELECT * FROM tblChiTietHDB";
            DataTable dtCTHDB = SqlFunctions.GetDataToTable(selectCTHDB);
            var tables = new Dictionary<string, DataTable>
            {
                { "HoaDonBan", dtHDB },
                { "ChiTietHDB", dtCTHDB }
            };
            SqlFunctions.ExportMultipleTablesToExcel(tables);
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtThanhTien.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin hoặc chọn hủy!", "Thông báo");
                return;
            }
            if (cbMaHang.SelectedIndex == 0)
            {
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

                string maNV = lbMaNV.Text.Trim();
                string maKH = lbMaKH.Text.Trim();
                string maHDB = txtMaHDB.Text.Trim();

                string update = $"UPDATE tblHoaDonBan SET MaNV = '{maNV}', MaKhach = '{maKH}' WHERE MaHDB = '{maHDB}'";
                sqlFunctions.QueryDatabase(update);

                MessageBox.Show("Đã lưu!", "Thông báo");
                Load1(maHDB);

                // Trạng thái button
                btnHuy.Visible = false;
                btnLuu.Visible = false;
                btnXoa.Enabled = true;
                btnExcel.Enabled = true;
                btnSua.Enabled = true;
                // Trạng thái DataGridView
                dgvHDB.Enabled = true;
            }
            else
            {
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
                string maHDB = txtMaHDB.Text.Trim();
                string maNV = lbMaNV.Text.Trim();
                string maKH = lbMaKH.Text.Trim();
                string maHang = cbMaHang.SelectedValue?.ToString();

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

                // Update tblChiTietHDB
                string udateHDB = $"UPDATE tblHoaDonBan SET MaNV = '{maNV}', MaKhach = '{maKH}', TongTien = {tongTien} WHERE MaHDB = '{maHDB}'";
                sqlFunctions.QueryDatabase(udateHDB);
                // Update tblChiTietHDB
                string updateCTHDB = $"UPDATE tblChiTietHDB SET DonGiaBan = {donGiaBan}, SoLuong = {soLuong}, GiamGia = {giamGia}, ThanhTien = {thanhTien} WHERE MaHDB = '{maHDB}' AND MaHang = '{maHang}'";
                sqlFunctions.QueryDatabase(updateCTHDB);

                MessageBox.Show("Đã lưu!", "Thông báo");
                Load2(maHDB, maHang);

                // Load lại dữ liệu cho DataGridView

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

                // Lấy MaHDB, MaNV, MaKhach trực tiếp từ dgvRow.Cells
                string maHDB = dgvRow.Cells[0].Value?.ToString() ?? "";
                string tenNV = dgvRow.Cells[2].Value?.ToString() ?? "";
                string tenKhach = dgvRow.Cells[4].Value?.ToString() ?? "";

                if (string.IsNullOrEmpty(maHDB))
                {
                    MessageBox.Show("Mã hóa đơn không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Lấy chi tiết
                DataTable dtChiTiet = (DataTable)dgvChiTietHDB.DataSource;
                DataRow[] chiTietRows = dtChiTiet.Select($"MaHDB = '{maHDB}'");

                if (chiTietRows.Length == 0)
                {
                    MessageBox.Show("Không tìm thấy chi tiết hóa đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DataTable dtChiTietHDB = dtChiTiet.Clone();
                foreach (var r in chiTietRows)
                    dtChiTietHDB.ImportRow(r);

                // Gọi hàm xuất PDF: truyền DataGridViewRow thay vì DataRow
                SqlFunctions.XuatPDFHoaDonBan(dgvRow, dtChiTietHDB, tenNV, tenKhach);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion
    }
}
