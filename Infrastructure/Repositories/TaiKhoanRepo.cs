using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025.Infrastructure.Repositories
{
    public class TaiKhoanRepo
    {
        public List<TaiKhoan> GetAll()
        {
            var list = new List<TaiKhoan>();
            string sql = "SELECT * FROM tblTaiKhoan";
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

        public TaiKhoan FindByUsername(string username)
        {
            string sql = "SELECT * FROM tblTaiKhoan WHERE TenTaiKhoan = @username";
            using (var conn = new DBConnection().Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return Map(reader);
                }
            }
            return null;
        }

        public int Insert(TaiKhoan tk)
        {
            string sql = @"INSERT INTO tblTaiKhoan (TenTaiKhoan, MatKhau, Email, HoTen, NgaySinh, QueQuan, GioiTinh, SDT)
                            VALUES (@TenTaiKhoan, @MatKhau, @Email, @HoTen, @NgaySinh, @QueQuan, @GioiTinh, @SDT)";
            using (var conn = new DBConnection().Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TenTaiKhoan", tk.TenTaiKhoan);
                cmd.Parameters.AddWithValue("@MatKhau", tk.MatKhau);
                cmd.Parameters.AddWithValue("@Email", (object?)tk.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@HoTen", (object?)tk.HoTen ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NgaySinh", (object?)tk.NgaySinh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@QueQuan", (object?)tk.QueQuan ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GioiTinh", (object?)tk.GioiTinh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SDT", (object?)tk.SDT ?? DBNull.Value);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Update(TaiKhoan tk)
        {
            string sql = @"UPDATE tblTaiKhoan SET MatKhau = @MatKhau, Email = @Email, HoTen = @HoTen, NgaySinh = @NgaySinh, QueQuan = @QueQuan, GioiTinh = @GioiTinh, SDT = @SDT
                            WHERE TenTaiKhoan = @TenTaiKhoan";
            using (var conn = new DBConnection().Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TenTaiKhoan", tk.TenTaiKhoan);
                cmd.Parameters.AddWithValue("@MatKhau", tk.MatKhau);
                cmd.Parameters.AddWithValue("@Email", (object?)tk.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@HoTen", (object?)tk.HoTen ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NgaySinh", (object?)tk.NgaySinh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@QueQuan", (object?)tk.QueQuan ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GioiTinh", (object?)tk.GioiTinh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SDT", (object?)tk.SDT ?? DBNull.Value);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Delete(string username)
        {
            string sql = "DELETE FROM tblTaiKhoan WHERE TenTaiKhoan = @TenTaiKhoan";
            using (var conn = new DBConnection().Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TenTaiKhoan", username);
                return cmd.ExecuteNonQuery();
            }
        }

        private TaiKhoan Map(SqlDataReader reader)
        {
            return new TaiKhoan
            {
                TenTaiKhoan = reader["TenTaiKhoan"].ToString(),
                MatKhau = reader["MatKhau"].ToString(),
                Email = reader["Email"] == DBNull.Value ? null : reader["Email"].ToString(),
                HoTen = reader["HoTen"] == DBNull.Value ? null : reader["HoTen"].ToString(),
                NgaySinh = reader["NgaySinh"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["NgaySinh"]),
                QueQuan = reader["QueQuan"] == DBNull.Value ? null : reader["QueQuan"].ToString(),
                GioiTinh = reader["GioiTinh"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["GioiTinh"]),
                SDT = reader["SDT"] == DBNull.Value ? null : reader["SDT"].ToString()
            };
        }
    }
}
