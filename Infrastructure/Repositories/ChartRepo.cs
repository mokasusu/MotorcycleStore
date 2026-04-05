using System.Data;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025.Infrastructure.Repositories
{
    public static class ChartRepo
    {
        public static string GetTongLuongNhanVien()
        {
            string query = @"SELECT FORMAT(SUM(cv.LuongThang), 'N0', 'vi-VN') AS TongLuong FROM tblNhanVien nv JOIN tblCongViec cv ON nv.MaCV = cv.MaCV";
            var dt = DataAccessHelper.GetDataToTable(query);
            if (dt.Rows.Count > 0 && dt.Rows[0]["TongLuong"] != DBNull.Value)
                return dt.Rows[0]["TongLuong"].ToString();
            return "0";
        }
        public static DataTable GetDoanhThuTheoThang()
        {
            string query = @"SELECT FORMAT(NgayBan, 'MM/yyyy') AS ThangNam, SUM(TongTien) AS TongTienThang FROM tblHoaDonBan WHERE NgayBan >= DATEFROMPARTS(YEAR(GETDATE()), 1, 1) AND NgayBan < DATEADD(MONTH, 1, EOMONTH(GETDATE())) GROUP BY FORMAT(NgayBan, 'MM/yyyy') ORDER BY MIN(NgayBan);";
            return DataAccessHelper.GetDataToTable(query);
        }
        public static DataTable GetChiPhiTheoThang()
        {
            string query = @"SELECT FORMAT(NgayNhap, 'MM/yyyy') AS ThangNam, SUM(TongTien) AS TongTienThang FROM tblHoaDonNhap WHERE NgayNhap >= DATEFROMPARTS(YEAR(GETDATE()), 1, 1) AND NgayNhap < DATEADD(MONTH, 1, EOMONTH(GETDATE())) GROUP BY FORMAT(NgayNhap, 'MM/yyyy') ORDER BY MIN(NgayNhap);";
            return DataAccessHelper.GetDataToTable(query);
        }
        public static DataTable GetSanPhamThongKe(string tuNgay, string denNgay)
        {
            string query = $@"SELECT hh.MaHang as 'Mã hàng', hh.TenHang as 'Tên hàng', ISNULL(nhap.TongSoLuongNhap, 0) AS 'Tổng số lượng nhập', ISNULL(ban.TongSoLuongBan, 0) AS 'Tổng số lượng bán' FROM tblDMHang hh LEFT JOIN (SELECT ctn.MaHang, SUM(ctn.SoLuong) AS TongSoLuongNhap FROM tblChiTietHDN ctn INNER JOIN tblHoaDonNhap pn ON ctn.MaHDN = pn.MaHDN WHERE pn.NgayNhap BETWEEN '{tuNgay}' AND '{denNgay}' GROUP BY ctn.MaHang) AS nhap ON hh.MaHang = nhap.MaHang LEFT JOIN (SELECT ctb.MaHang, SUM(ctb.SoLuong) AS TongSoLuongBan FROM tblChiTietHDB ctb INNER JOIN tblHoaDonBan pb ON ctb.MaHDB = pb.MaHDB WHERE pb.NgayBan BETWEEN '{tuNgay}' AND '{denNgay}' GROUP BY ctb.MaHang) AS ban ON hh.MaHang = ban.MaHang ORDER BY hh.MaHang;";
            return DataAccessHelper.GetDataToTable(query);
        }
        public static DataTable GetNhanVienThongKe(string tuNgay, string denNgay)
        {
            string query = $@"SELECT nv.manv as 'Mã NV',nv.tennv as 'Tên nhân viên', COUNT(hd.MaHDB) AS 'Số đơn bán', ISNULL(SUM(hd.tongtien), 0) AS 'Tổng tiền' FROM tblNhanVien nv LEFT JOIN tblHoaDonBan hd ON nv.manv = hd.manv AND hd.NgayBan BETWEEN '{tuNgay}' AND '{denNgay}' GROUP BY nv.manv, nv.tennv";
            return DataAccessHelper.GetDataToTable(query);
        }
        public static DataTable GetHoaDonThongKe(string tuNgay, string denNgay, string type)
        {
            string table = type == "Nhap" ? "tblHoaDonNhap" : "tblHoaDonBan";
            string dateCol = type == "Nhap" ? "NgayNhap" : "NgayBan";
            string maCol = type == "Nhap" ? "MaHDN" : "MaHDB";
            string query = $@"SELECT {maCol} as 'Mã', MaNV as 'Mã NV', FORMAT({dateCol}, 'dd/MM/yyyy') as 'Ngày', TongTien as 'Tổng tiền' FROM {table} WHERE {dateCol} BETWEEN '{tuNgay}' AND '{denNgay}'";
            return DataAccessHelper.GetDataToTable(query);
        }
    }
}
