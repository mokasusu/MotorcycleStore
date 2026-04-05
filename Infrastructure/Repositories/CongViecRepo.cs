using System.Collections.Generic;
using System.Data.SqlClient;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025.Infrastructure.Repositories
{
    public class CongViecRepo
    {
        private readonly DBConnection _db = new DBConnection();

        public List<CongViec> GetAll()
        {
            var result = new List<CongViec>();
            string sql = "SELECT * FROM tblCongViec";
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

        public CongViec GetById(string maCV)
        {
            string sql = "SELECT * FROM tblCongViec WHERE MaCV = @MaCV";
            using (var conn = _db.Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaCV", maCV);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return Map(reader);
                }
            }
            return null;
        }

        public int Insert(CongViec cv)
        {
            string sql = "INSERT INTO tblCongViec (MaCV, TenCV, LuongThang) VALUES (@MaCV, @TenCV, @LuongThang)";
            using (var conn = _db.Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaCV", cv.MaCV);
                cmd.Parameters.AddWithValue("@TenCV", cv.TenCV);
                cmd.Parameters.AddWithValue("@LuongThang", cv.LuongThang);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Update(CongViec cv)
        {
            string sql = "UPDATE tblCongViec SET TenCV = @TenCV, LuongThang = @LuongThang WHERE MaCV = @MaCV";
            using (var conn = _db.Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaCV", cv.MaCV);
                cmd.Parameters.AddWithValue("@TenCV", cv.TenCV);
                cmd.Parameters.AddWithValue("@LuongThang", cv.LuongThang);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Delete(string maCV)
        {
            string sql = "DELETE FROM tblCongViec WHERE MaCV = @MaCV";
            using (var conn = _db.Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaCV", maCV);
                return cmd.ExecuteNonQuery();
            }
        }

        private CongViec Map(SqlDataReader reader)
        {
            return new CongViec(
                reader["MaCV"].ToString(),
                reader["TenCV"].ToString(),
                reader["LuongThang"] != null ? (decimal)reader["LuongThang"] : 0
            );
        }
    }
}
