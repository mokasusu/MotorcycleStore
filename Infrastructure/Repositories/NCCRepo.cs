using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025.Infrastructure.Repositories
{
    public class NCCRepo
    {
        public List<NCC> GetAll()
        {
            var list = new List<NCC>();
            using (var conn = new DBConnection().Connect())
            {
                var cmd = new SqlCommand("SELECT MaNCC, TenNCC, DiaChi, DienThoai FROM tblNhaCungCap", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new NCC(
                            reader["MaNCC"].ToString(),
                            reader["TenNCC"].ToString(),
                            reader["DiaChi"].ToString(),
                            reader["DienThoai"].ToString()
                        ));
                    }
                }
            }
            return list;
        }

        public NCC GetById(string maNCC)
        {
            using (var conn = new DBConnection().Connect())
            {
                var cmd = new SqlCommand("SELECT MaNCC, TenNCC, DiaChi, DienThoai FROM tblNhaCungCap WHERE MaNCC = @MaNCC", conn);
                cmd.Parameters.AddWithValue("@MaNCC", maNCC);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new NCC(
                            reader["MaNCC"].ToString(),
                            reader["TenNCC"].ToString(),
                            reader["DiaChi"].ToString(),
                            reader["DienThoai"].ToString()
                        );
                    }
                }
            }
            return null;
        }

        public bool Insert(NCC ncc)
        {
            using (var conn = new DBConnection().Connect())
            {
                var cmd = new SqlCommand("INSERT INTO tblNhaCungCap (MaNCC, TenNCC, DiaChi, DienThoai) VALUES (@MaNCC, @TenNCC, @DiaChi, @DienThoai)", conn);
                cmd.Parameters.AddWithValue("@MaNCC", ncc.MaNCC);
                cmd.Parameters.AddWithValue("@TenNCC", ncc.TenNCC);
                cmd.Parameters.AddWithValue("@DiaChi", ncc.DiaChi);
                cmd.Parameters.AddWithValue("@DienThoai", ncc.SDT);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(NCC ncc)
        {
            using (var conn = new DBConnection().Connect())
            {
                var cmd = new SqlCommand("UPDATE tblNhaCungCap SET TenNCC = @TenNCC, DiaChi = @DiaChi, DienThoai = @DienThoai WHERE MaNCC = @MaNCC", conn);
                cmd.Parameters.AddWithValue("@MaNCC", ncc.MaNCC);
                cmd.Parameters.AddWithValue("@TenNCC", ncc.TenNCC);
                cmd.Parameters.AddWithValue("@DiaChi", ncc.DiaChi);
                cmd.Parameters.AddWithValue("@DienThoai", ncc.SDT);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(string maNCC)
        {
            using (var conn = new DBConnection().Connect())
            {
                var cmd = new SqlCommand("DELETE FROM tblNhaCungCap WHERE MaNCC = @MaNCC", conn);
                cmd.Parameters.AddWithValue("@MaNCC", maNCC);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
