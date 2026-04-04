using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Quan_ly_ban_xe_may_2025.Functions;

namespace Quan_ly_ban_xe_may_2025.Views.UsThongke
{
    public partial class UsThongKeHoaDon : UserControl
    {
        public UsThongKeHoaDon()
        {
            InitializeComponent();
        }

        SqlFunctions sqlFunctions = new SqlFunctions();
        DataTable dt = new DataTable();

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (cbTimKiem.SelectedIndex == 0)
            {
                if (checkNgayVaGia())
                {
                    hoaDonNhapTheoGiaVaNgay();
                }
                else
                {
                    if (checkNgay())
                    {
                        hoaDonNhapTheoNgay();
                    }
                    else
                    {
                        if (checkGia())
                        {
                            hoaDonNhapTheoGia();
                        }
                        else
                        {
                            hoaDonNhap();
                        }
                    }
                }
            }
            else
            {
                if (checkNgayVaGia())
                {
                    hoaDonBanTheoNgayVaGia();
                }
                else
                {
                    if (checkNgay())
                    {
                        hoaDonBanTheoNgay();
                    }
                    else
                    {
                        if (checkGia())
                        {
                            hoaDonBanTheoGia();
                        }
                        else
                        {
                            hoaDonBan();
                        }
                    }
                }
            }
        }

        private void btnXemHang_Click(object sender, EventArgs e)
        {
            if (cbTimKiem.SelectedIndex == 0)
            {
                string maHDN = dataGridViewThongKeHoaDon.CurrentRow.Cells["Mã HDN"].Value?.ToString();
                frmChiTietDonNhap donNhap = new frmChiTietDonNhap(maHDN);
                donNhap.ShowDialog();
            }
            else
            {
                string maHDB = dataGridViewThongKeHoaDon.CurrentRow.Cells["Mã HDB"].Value?.ToString();
                frmChiTietDonBan donBan = new frmChiTietDonBan(maHDB);
                donBan.ShowDialog();
            }
        }

        private void dataGridViewThongKeSanPham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        public void hoaDonNhap()
        {
            String select = @$"select MaHDN as 'Mã HDN', MaNV as 'Mã NV', FORMAT(NgayNhap, 'dd/MM/yyyy') as 'Ngày Nhập', TongTien as 'Tổng tiền'
                                from tblHoaDonNhap 
                                where (MaHDN like N'%{txtTimKiem.Text.Trim()}%' or MaNV like '%{txtTimKiem.Text.Trim()}%')";
            dt.Clear();
            sqlFunctions.LoadDataGridView(dt, dataGridViewThongKeHoaDon, select);
            soLuongDon();
            tongTien();
        }
        public void hoaDonNhapTheoGia()
        {
            String select = @$"select MaHDN as 'Mã HDN', MaNV as 'Mã NV', FORMAT(NgayNhap, 'dd/MM/yyyy') as 'Ngày Nhập', TongTien as 'Tổng tiền'
                                from tblHoaDonNhap 
                                where (MaHDN like N'%{txtTimKiem.Text.Trim()}%' or MaNV like '%{txtTimKiem.Text.Trim()}%')
                                and (TongTien between '{txtGiaTu.Text}' and '{txtGiaDen.Text}' )";
            dt.Clear();
            sqlFunctions.LoadDataGridView(dt, dataGridViewThongKeHoaDon, select);
            soLuongDon();
            tongTien();
        }
        public void hoaDonNhapTheoNgay()
        {
            String select = @$"select MaHDN as 'Mã HDN', MaNV as 'Mã NV', FORMAT(NgayNhap, 'dd/MM/yyyy') as 'Ngày Nhập', TongTien as 'Tổng tiền'
                                from tblHoaDonNhap 
                                where (MaHDN like N'%{txtTimKiem.Text.Trim()}%' or MaNV like '%{txtTimKiem.Text.Trim()}%')
                                and (NgayNhap between '{dtpTu.Value.ToString()}' and '{dtpDen.Value.ToString()}')";
            dt.Clear();
            sqlFunctions.LoadDataGridView(dt, dataGridViewThongKeHoaDon, select);
            soLuongDon();
            tongTien();
        }
        public void hoaDonNhapTheoGiaVaNgay()
        {
            String select = @$"select MaHDN as 'Mã HDN', MaNV as 'Mã NV', FORMAT(NgayNhap, 'dd/MM/yyyy') as 'Ngày Nhập', TongTien as 'Tổng tiền'
                from tblHoaDonNhap 
                where (MaHDN like '%{txtTimKiem.Text.Trim()}%' or MaNV like '%{txtTimKiem.Text.Trim()}%')
                and (TongTien between '{txtGiaTu.Text}' and '{txtGiaDen.Text}' )
                and (NgayNhap between '{dtpTu.Value.ToString()}' and '{dtpDen.Value.ToString()}' )";
            dt.Clear();
            sqlFunctions.LoadDataGridView(dt, dataGridViewThongKeHoaDon, select);
            soLuongDon();
            tongTien();
        }
        public void hoaDonBan()
        {
            String select = @$"select MaHDB as 'Mã HDB', MaNV as 'Mã NV', FORMAT(NgayBan, 'dd/MM/yyyy') as 'Ngày bán', TongTien as 'Tổng tiền'
            from tblHoaDonBan where (MaHDB like '%{txtTimKiem.Text.Trim()}%' or MaNV like '%{txtTimKiem.Text.Trim()}%')";
            dt.Clear();
            sqlFunctions.LoadDataGridView(dt, dataGridViewThongKeHoaDon, select);
            soLuongDon();
            tongTien();
        }

        public void hoaDonBanTheoNgay()
        {
            String select = @$"select MaHDB as 'Mã HDB', MaNV as 'Mã NV', FORMAT(NgayBan, 'dd/MM/yyyy') as 'Ngày bán', TongTien as 'Tổng tiền'
                                from tblHoaDonBan
                                where (MaHDB like N'%{txtTimKiem.Text.Trim()}%' or MaNV like '%{txtTimKiem.Text.Trim()}%')
                                and (NgayBan between '{dtpTu.Value.ToString()}' and '{dtpDen.Value.ToString()}')";
            dt.Clear();
            sqlFunctions.LoadDataGridView(dt, dataGridViewThongKeHoaDon, select);
            soLuongDon();
            tongTien();
        }

        public void hoaDonBanTheoGia()
        {
            String select = @$"select MaHDB as 'Mã HDB', MaNV as 'Mã NV', FORMAT(NgayBan, 'dd/MM/yyyy') as 'Ngày bán', TongTien as 'Tổng tiền'
                                from tblHoaDonBan
                                where (MaHDB like N'%{txtTimKiem.Text.Trim()}%' or MaNV like '%{txtTimKiem.Text.Trim()}%')
                                and (TongTien between '{txtGiaTu.Text}' and '{txtGiaDen.Text}' )";
            dt.Clear();
            sqlFunctions.LoadDataGridView(dt, dataGridViewThongKeHoaDon, select);
            soLuongDon();
            tongTien();
        }
        public void hoaDonBanTheoNgayVaGia()
        {
            String select = @$"select MaHDB as 'Mã HDB', MaNV as 'Mã NV', FORMAT(NgayBan, 'dd/MM/yyyy') as 'Ngày bán', TongTien as 'Tổng tiền'
                                from tblHoaDonBan
                                where (MaHDB like N'%{txtTimKiem.Text.Trim()}%' or MaNV like '%{txtTimKiem.Text.Trim()}%')
                                and (TongTien between '{txtGiaTu.Text}' and '{txtGiaDen.Text}' )
                                and(NgayBan between '{dtpTu.Value.ToString()}' and '{dtpDen.Value.ToString()}')";
            dt.Clear();
            sqlFunctions.LoadDataGridView(dt, dataGridViewThongKeHoaDon, select);
            soLuongDon();
            tongTien();
        }

        private void UsThongKeHoaDon_Load(object sender, EventArgs e)
        {
            cbTimKiem.SelectedIndex = 0;
            hoaDonNhap();
            dtpTu.Format = DateTimePickerFormat.Custom;
            dtpTu.CustomFormat = " ";
            dtpTu.ShowCheckBox = true;
            dtpTu.Checked = false;

            dtpDen.Format = DateTimePickerFormat.Custom;
            dtpDen.CustomFormat = " ";
            dtpDen.ShowCheckBox = true;
            dtpDen.Checked = false;
        }

        private void cbTimKiem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTimKiem.SelectedIndex == 0)
            {
                hoaDonNhap();
                dtpTu.Checked = false;
                dtpDen.Checked = false;
                txtTimKiem.Text = "";
                txtGiaTu.Text = "";
                txtGiaDen.Text = "";
            }
            else
            {
                dtpTu.Checked = false;
                dtpDen.Checked = false;
                txtTimKiem.Text = "";
                txtGiaTu.Text = "";
                txtGiaDen.Text = "";
                hoaDonBan();
            }
        }

        private void txtGiaTu_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtGiaDen_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        public bool checkNgay()
        {
            if (dtpTu.Checked && dtpDen.Checked) return true;
            return false;
        }
        public bool checkGia()
        {
            if (txtGiaTu.Text != "" && txtGiaDen.Text != "") return true;
            return false;
        }

        public bool checkNgayVaGia()
        {
            if (checkNgay() && checkGia()) return true;
            return false;
        }

        private void dtpTu_ValueChanged(object sender, EventArgs e)
        {
            dtpTu.CustomFormat = dtpTu.Checked ? "dd/MM/yyyy" : " ";

            if (cbTimKiem.SelectedIndex == 0)
            {
                if (checkNgay())
                {
                    if (checkGia())
                    {
                        hoaDonNhapTheoGiaVaNgay();
                    }
                    else
                    {
                        hoaDonNhapTheoNgay();
                    }
                }
                else
                {
                    if (checkGia())
                    {
                        hoaDonNhapTheoGia();
                    }
                    else
                    {
                        hoaDonNhap();
                    }
                }
            }
            else
            {
                if (checkNgay())
                {
                    if (checkGia())
                    {
                        hoaDonBanTheoNgayVaGia();
                    }
                    else
                    {
                        hoaDonBanTheoNgay();
                    }
                }
                else
                {
                    if (checkGia())
                    {
                        hoaDonBanTheoGia();
                    }
                    else
                    {
                        hoaDonBan();
                    }
                }
            }
        }

        private void dtpDen_ValueChanged(object sender, EventArgs e)
        {
            dtpDen.CustomFormat = dtpDen.Checked ? "dd/MM/yyyy" : " ";

            if (cbTimKiem.SelectedIndex == 0)
            {
                if (checkNgay())
                {
                    if (checkGia())
                    {
                        hoaDonNhapTheoGiaVaNgay();
                    }
                    else
                    {
                        hoaDonNhapTheoNgay();
                    }
                }
                else
                {
                    if (checkGia())
                    {
                        hoaDonNhapTheoGia();
                    }
                    else
                    {
                        hoaDonNhap();
                    }
                }
            }
            else
            {
                if (checkNgay())
                {
                    if (checkGia())
                    {
                        hoaDonBanTheoNgayVaGia();
                    }
                    else
                    {
                        hoaDonBanTheoNgay();
                    }
                }
                else
                {
                    if (checkGia())
                    {
                        hoaDonBanTheoGia();
                    }
                    else
                    {
                        hoaDonBan();
                    }
                }
            }
        }

        private void txtGiaTu_TextChanged(object sender, EventArgs e)
        {
            if (cbTimKiem.SelectedIndex == 0)
            {
                if (txtGiaTu.Text != "" && checkGia())
                {
                    if (checkNgay())
                    {
                        hoaDonNhapTheoGiaVaNgay();
                    }
                    else
                    {
                        hoaDonNhapTheoGia();
                    }
                }
                else
                {
                    if (checkNgay())
                    {
                        hoaDonNhapTheoNgay();
                    }
                    else
                    {
                        hoaDonNhap();
                    }
                }
            }
            else
            {
                if (txtGiaTu.Text != "" && checkGia())
                {
                    if (checkNgay())
                    {
                        hoaDonBanTheoNgayVaGia();
                    }
                    else
                    {
                        hoaDonBanTheoGia();
                    }
                }
                else
                {
                    if (checkNgay())
                    {
                        hoaDonBanTheoNgay();
                    }
                    else
                    {
                        hoaDonBan();
                    }
                }
            }
        }

        private void txtGiaDen_TextChanged_1(object sender, EventArgs e)
        {
            if (cbTimKiem.SelectedIndex == 0)
            {
                if (txtGiaDen.Text != "" && checkGia())
                {
                    if (checkNgay())
                    {
                        hoaDonNhapTheoGiaVaNgay();
                    }
                    else
                    {
                        hoaDonNhapTheoGia();
                    }
                }
                else
                {
                    if (checkNgay())
                    {
                        hoaDonNhapTheoNgay();
                    }
                    else
                    {
                        hoaDonNhap();
                    }
                }
            }
            else
            {
                if (txtGiaDen.Text != "" && checkGia())
                {
                    if (checkNgay())
                    {
                        hoaDonBanTheoNgayVaGia();
                    }
                    else
                    {
                        hoaDonBanTheoGia();
                    }
                }
                else
                {
                    if (checkNgay())
                    {
                        hoaDonBanTheoNgay();
                    }
                    else
                    {
                        hoaDonBan();
                    }
                }
            }
        }

        private void dataGridViewThongKeHoaDon_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((dataGridViewThongKeHoaDon.Columns[e.ColumnIndex].Name == "Tổng tiền") && e.Value != null)
            {
                if (decimal.TryParse(e.Value.ToString(), out decimal value))
                {
                    CultureInfo culture = new CultureInfo("vi-VN");
                    e.Value = value.ToString("C0", culture);
                    e.FormattingApplied = true;
                }
            }
        }
        public void tongTien()
        {
            decimal tongTien = 0;

            foreach (DataGridViewRow row in dataGridViewThongKeHoaDon.Rows)
            {
                // Kiểm tra dòng không phải là dòng mới (new row)
                if (!row.IsNewRow)
                {
                    object cellValue = row.Cells["Tổng tiền"].Value;

                    if (cellValue != null && decimal.TryParse(cellValue.ToString(), out decimal giaTri))
                    {
                        tongTien += giaTri;
                    }
                }
            }
            CultureInfo culture = new CultureInfo("vi-VN");
            lbTien.Text = tongTien.ToString("C0", culture);
        }
        public void soLuongDon()
        {
            decimal dem = 0;

            foreach (DataGridViewRow row in dataGridViewThongKeHoaDon.Rows)
            {
                // Kiểm tra dòng không phải là dòng mới (new row)
                if (!row.IsNewRow)
                {
                    dem++;
                }
            }
            lbSoDon.Text = dem.ToString();
        }
    }
}
