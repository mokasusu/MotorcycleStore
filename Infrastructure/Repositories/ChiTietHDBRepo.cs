using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025.Infrastructure.Repositories
{
    public class ChiTietHDBRepo
    {
        public int Insert(ChiTietHDB ct)
        {
            string sql = @"INSERT INTO tblChiTietHDB (MaHDB, MaHang, SoLuong, GiamGia, ThanhTien) VALUES (@MaHDB, @MaHang, @SoLuong, @GiamGia, @ThanhTien)";
            using (var conn = new DBConnection().Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaHDB", ct.MaDDH);
                cmd.Parameters.AddWithValue("@MaHang", ct.MaHang);
                cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                cmd.Parameters.AddWithValue("@GiamGia", ct.GiamGia);
                cmd.Parameters.AddWithValue("@ThanhTien", ct.ThanhTien);
                return cmd.ExecuteNonQuery();
            }
        }
        // Add more CRUD methods if needed
    }
}
