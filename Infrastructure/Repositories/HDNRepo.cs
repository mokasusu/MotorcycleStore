using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025.Infrastructure.Repositories
{
    public class HDNRepo
    {
        private readonly DBConnection _db = new DBConnection();

        public List<HDN> GetAll()
        {
            var result = new List<HDN>();
            string sql = "SELECT * FROM tblHoaDonNhap";
            using (var conn = _db.Connect())
            using (var cmd = new SqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    result.Add(Map(reader));
                }
            }
            return result;
        }

        public HDN GetById(string maHDN)
        {
            string sql = "SELECT * FROM tblHoaDonNhap WHERE MaHDN = @MaHDN";
            using (var conn = _db.Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaHDN", maHDN);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return Map(reader);
                }
            }
            return null;
        }

        public int Insert(HDN hdn)
        {
            string sql = @"INSERT INTO tblHoaDonNhap (MaHDN, MaNV, NgayNhap, MaNCC, TongTien) VALUES (@MaHDN, @MaNV, @NgayNhap, @MaNCC, @TongTien)";
            using (var conn = _db.Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaHDN", hdn.MaHDN);
                cmd.Parameters.AddWithValue("@MaNV", hdn.MaNV);
                cmd.Parameters.AddWithValue("@NgayNhap", hdn.NgayNhap);
                cmd.Parameters.AddWithValue("@MaNCC", hdn.MaNCC);
                cmd.Parameters.AddWithValue("@TongTien", hdn.TongTien);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Update(HDN hdn)
        {
            string sql = @"UPDATE tblHoaDonNhap SET MaNV = @MaNV, NgayNhap = @NgayNhap, MaNCC = @MaNCC, TongTien = @TongTien WHERE MaHDN = @MaHDN";
            using (var conn = _db.Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaHDN", hdn.MaHDN);
                cmd.Parameters.AddWithValue("@MaNV", hdn.MaNV);
                cmd.Parameters.AddWithValue("@NgayNhap", hdn.NgayNhap);
                cmd.Parameters.AddWithValue("@MaNCC", hdn.MaNCC);
                cmd.Parameters.AddWithValue("@TongTien", hdn.TongTien);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Delete(string maHDN)
        {
            string sql = "DELETE FROM tblHoaDonNhap WHERE MaHDN = @MaHDN";
            using (var conn = _db.Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaHDN", maHDN);
                return cmd.ExecuteNonQuery();
            }
        }

        private HDN Map(SqlDataReader reader)
        {
            return new HDN(
                reader["MaHDN"].ToString(),
                reader["MaNV"].ToString(),
                Convert.ToDateTime(reader["NgayNhap"]),
                reader["MaNCC"].ToString(),
                Convert.ToDecimal(reader["TongTien"])
            );
        }
    }
}