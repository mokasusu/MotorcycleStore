using System;

namespace Quan_ly_ban_xe_may_2025.Application.Helpers
{
    public static class CodeHelper
    {
        // Sinh mã hóa đơn bán theo cấu trúc ByyMMddXXX (B: bán, yyMMdd: ngày, XXX: random)

        // Hybrid: Sinh mã hóa đơn bán theo chuẩn tăng số thứ tự trong ngày
        public static string TaoMaHDB()
        {
            string prefix = "B";
            string date = DateTime.Now.ToString("yyMMdd");
            string maGoc = prefix + date;

            // Kết nối DB
            var connectionType = Type.GetType("System.Data.SqlClient.SqlConnection, System.Data.SqlClient");
            var commandType = Type.GetType("System.Data.SqlClient.SqlCommand, System.Data.SqlClient");
            var dbConnectionType = Type.GetType("Quan_ly_ban_xe_may_2025.Infrastructure.Database.DBConnection, Quan_ly_ban_xe_may_2025.Infrastructure.Database");
            if (connectionType == null || commandType == null || dbConnectionType == null)
                return maGoc + new Random().Next(1, 1000).ToString("D3"); // fallback random nếu không có DB

            dynamic? connection = dbConnectionType.GetProperty("connection")?.GetValue(null);
            if (connection == null || connection.State.ToString() == "Closed")
            {
                var dbConn = Activator.CreateInstance(dbConnectionType);
                connection = dbConn?.GetType().GetMethod("Connect")?.Invoke(dbConn, null);
            }

            string query = $"SELECT MAX(MaHDB) FROM tblHoaDonBan WHERE MaHDB LIKE '{maGoc}%'";
            dynamic cmd = Activator.CreateInstance(commandType, query, connection);
            object result = cmd.ExecuteScalar();

            int soThuTu = 1;
            if (result != null && result != DBNull.Value)
            {
                string maCuoi = result.ToString();
                string soCuoi = maCuoi.Substring(maCuoi.Length - 3);
                int.TryParse(soCuoi, out soThuTu);
                soThuTu += 1;
            }
            string maMoi = maGoc + soThuTu.ToString("D3");
            return maMoi;
        }

        // Sinh mã hóa đơn nhập theo cấu trúc NyyMMddXXX (N: nhập, yyMMdd: ngày, XXX: random)
        // Hybrid: Sinh mã hóa đơn nhập theo chuẩn tăng số thứ tự trong ngày
        public static string TaoMaHDN()
        {
            string prefix = "N";
            string date = DateTime.Now.ToString("yyMMdd");
            string maGoc = prefix + date;

            // Kết nối DB
            var connectionType = Type.GetType("System.Data.SqlClient.SqlConnection, System.Data.SqlClient");
            var commandType = Type.GetType("System.Data.SqlClient.SqlCommand, System.Data.SqlClient");
            var dbConnectionType = Type.GetType("Quan_ly_ban_xe_may_2025.Infrastructure.Database.DBConnection, Quan_ly_ban_xe_may_2025.Infrastructure.Database");
            if (connectionType == null || commandType == null || dbConnectionType == null)
                return maGoc + new Random().Next(1, 1000).ToString("D3"); // fallback random nếu không có DB

            dynamic? connection = dbConnectionType.GetProperty("connection")?.GetValue(null);
            if (connection == null || connection.State.ToString() == "Closed")
            {
                var dbConn = Activator.CreateInstance(dbConnectionType);
                connection = dbConn?.GetType().GetMethod("Connect")?.Invoke(dbConn, null);
            }

            string query = $"SELECT MAX(MaHDN) FROM tblHoaDonNhap WHERE MaHDN LIKE '{maGoc}%'";
            dynamic cmd = Activator.CreateInstance(commandType, query, connection);
            object result = cmd.ExecuteScalar();

            int soThuTu = 1;
            if (result != null && result != DBNull.Value)
            {
                string maCuoi = result.ToString();
                string soCuoi = maCuoi.Substring(maCuoi.Length - 3);
                int.TryParse(soCuoi, out soThuTu);
                soThuTu += 1;
            }
            string maMoi = maGoc + soThuTu.ToString("D3");
            return maMoi;
        }
    }
}
