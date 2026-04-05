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
            string sql = @"INSERT INTO tblChiTietHDB (MaHDB, MaHang, SoLuong, DonGiaBan, GiamGia, ThanhTien) VALUES (@MaHDB, @MaHang, @SoLuong, @DonGiaBan, @GiamGia, @ThanhTien)";
            using (var conn = new DBConnection().Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaHDB", ct.MaDDH);
                cmd.Parameters.AddWithValue("@MaHang", ct.MaHang);
                cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                cmd.Parameters.AddWithValue("@DonGiaBan", ct.DonGiaBan);
                cmd.Parameters.AddWithValue("@GiamGia", ct.GiamGia);
                cmd.Parameters.AddWithValue("@ThanhTien", ct.ThanhTien);
                return cmd.ExecuteNonQuery();
            }
        }

        public List<ChiTietHDB> GetAll()
        {
            var list = new List<ChiTietHDB>();
            string sql = "SELECT MaHDB, MaHang, SoLuong, DonGiaBan, GiamGia, ThanhTien FROM tblChiTietHDB";
            using (var conn = new DBConnection().Connect())
            using (var cmd = new SqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(new ChiTietHDB
                    {
                        MaDDH = reader["MaHDB"].ToString(),
                        MaHang = reader["MaHang"].ToString(),
                        SoLuong = Convert.ToInt32(reader["SoLuong"]),
                        DonGiaBan = reader["DonGiaBan"] != DBNull.Value ? Convert.ToDecimal(reader["DonGiaBan"]) : 0,
                        GiamGia = Convert.ToDecimal(reader["GiamGia"]),
                        ThanhTien = Convert.ToDecimal(reader["ThanhTien"])
                    });
                }
            }
            return list;
        }

        public List<ChiTietHDB> GetByMaHDB(string maHDB)
        {
            var list = new List<ChiTietHDB>();
            string sql = "SELECT MaHDB, MaHang, SoLuong, DonGiaBan, GiamGia, ThanhTien FROM tblChiTietHDB WHERE MaHDB = @MaHDB";
            using (var conn = new DBConnection().Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaHDB", maHDB);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new ChiTietHDB
                        {
                            MaDDH = reader["MaHDB"].ToString(),
                            MaHang = reader["MaHang"].ToString(),
                            SoLuong = Convert.ToInt32(reader["SoLuong"]),
                            DonGiaBan = reader["DonGiaBan"] != DBNull.Value ? Convert.ToDecimal(reader["DonGiaBan"]) : 0,
                            GiamGia = Convert.ToDecimal(reader["GiamGia"]),
                            ThanhTien = Convert.ToDecimal(reader["ThanhTien"])
                        });
                    }
                }
            }
            return list;
        }

        public int Update(ChiTietHDB ct)
        {
            string sql = @"UPDATE tblChiTietHDB SET SoLuong = @SoLuong, DonGiaBan = @DonGiaBan, GiamGia = @GiamGia, ThanhTien = @ThanhTien WHERE MaHDB = @MaHDB AND MaHang = @MaHang";
            using (var conn = new DBConnection().Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaHDB", ct.MaDDH);
                cmd.Parameters.AddWithValue("@MaHang", ct.MaHang);
                cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                cmd.Parameters.AddWithValue("@DonGiaBan", ct.DonGiaBan);
                cmd.Parameters.AddWithValue("@GiamGia", ct.GiamGia);
                cmd.Parameters.AddWithValue("@ThanhTien", ct.ThanhTien);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Delete(string maHDB, string maHang)
        {
            string sql = "DELETE FROM tblChiTietHDB WHERE MaHDB = @MaHDB AND MaHang = @MaHang";
            using (var conn = new DBConnection().Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaHDB", maHDB);
                cmd.Parameters.AddWithValue("@MaHang", maHang);
                return cmd.ExecuteNonQuery();
            }
        }

        public int DeleteByMaHDB(string maHDB)
        {
            string sql = "DELETE FROM tblChiTietHDB WHERE MaHDB = @MaHDB";
            using (var conn = new DBConnection().Connect())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaHDB", maHDB);
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
