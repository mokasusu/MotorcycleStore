using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025.Infrastructure.Repositories
{
    public class HDBRepo
    {
        public List<HDB> GetAll()
        {
            var list = new List<HDB>();
            string sql = "SELECT * FROM tblHoaDonBan";
            using (var conn = new DBConnection().Connect())
            using (var cmd = new SqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(Map(reader));
                }
            }
            return list;
        }

        public HDB GetById(string maHDB)
        {
            string sql = "SELECT * FROM tblHoaDonBan WHERE MaHDB = @MaHDB";
            using (var conn = new DBConnection().Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaHDB", maHDB);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return Map(reader);
                }
            }
            return null;
        }

        public int Insert(HDB hdb)
        {
            string sql = @"INSERT INTO tblHoaDonBan (MaHDB, MaNV, MaKH, NgayBan, Thue, TongTien) VALUES (@MaHDB, @MaNV, @MaKH, @NgayBan, @Thue, @TongTien)";
            using (var conn = new DBConnection().Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaHDB", hdb.MaDDH);
                cmd.Parameters.AddWithValue("@MaNV", hdb.MaNV);
                cmd.Parameters.AddWithValue("@MaKH", hdb.MaKH);
                cmd.Parameters.AddWithValue("@NgayBan", hdb.NgayMua);
                cmd.Parameters.AddWithValue("@Thue", hdb.Thue);
                cmd.Parameters.AddWithValue("@TongTien", hdb.TongTien);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Update(HDB hdb)
        {
            string sql = @"UPDATE tblHoaDonBan SET MaNV = @MaNV, MaKH = @MaKH, NgayBan = @NgayBan, Thue = @Thue, TongTien = @TongTien WHERE MaHDB = @MaHDB";
            using (var conn = new DBConnection().Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaHDB", hdb.MaDDH);
                cmd.Parameters.AddWithValue("@MaNV", hdb.MaNV);
                cmd.Parameters.AddWithValue("@MaKH", hdb.MaKH);
                cmd.Parameters.AddWithValue("@NgayBan", hdb.NgayMua);
                cmd.Parameters.AddWithValue("@Thue", hdb.Thue);
                cmd.Parameters.AddWithValue("@TongTien", hdb.TongTien);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Delete(string maHDB)
        {
            string sql = "DELETE FROM tblHoaDonBan WHERE MaHDB = @MaHDB";
            using (var conn = new DBConnection().Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaHDB", maHDB);
                return cmd.ExecuteNonQuery();
            }
        }

        private HDB Map(SqlDataReader reader)
        {
            return new HDB
            {
                MaDDH = reader["MaHDB"].ToString(),
                MaNV = reader["MaNV"].ToString(),
                MaKH = reader["MaKH"].ToString(),
                NgayMua = Convert.ToDateTime(reader["NgayBan"]),
                Thue = reader["Thue"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["Thue"]),
                TongTien = reader["TongTien"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["TongTien"])
            };
        }
    }
}
