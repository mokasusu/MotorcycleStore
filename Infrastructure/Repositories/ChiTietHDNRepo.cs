using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025.Infrastructure.Repositories
{
	public class ChiTietHDNRepo
	{
		private readonly DBConnection _db = new DBConnection();

		public List<ChiTietHDN> GetByHDN(string maHDN)
		{
			var result = new List<ChiTietHDN>();
			string sql = "SELECT * FROM tblChiTietHDN WHERE MaHDN = @MaHDN";
			using (var conn = _db.Connect())
			using (var cmd = new SqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@MaHDN", maHDN);
				using (var reader = cmd.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(Map(reader));
					}
				}
			}
			return result;
		}

		public int Insert(ChiTietHDN ct)
		{
			string sql = @"INSERT INTO tblChiTietHDN (MaHDN, MaHang, SoLuong, DonGia, ThanhTien) VALUES (@MaHDN, @MaHang, @SoLuong, @DonGia, @ThanhTien)";
			using (var conn = _db.Connect())
			using (var cmd = new SqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@MaHDN", ct.MaHDN);
				cmd.Parameters.AddWithValue("@MaHang", ct.MaHang);
				cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
				cmd.Parameters.AddWithValue("@DonGia", ct.DonGia);
				cmd.Parameters.AddWithValue("@ThanhTien", ct.ThanhTien);
				return cmd.ExecuteNonQuery();
			}
		}

		public int Update(ChiTietHDN ct)
		{
			string sql = @"UPDATE tblChiTietHDN SET SoLuong = @SoLuong, DonGia = @DonGia, ThanhTien = @ThanhTien WHERE MaHDN = @MaHDN AND MaHang = @MaHang";
			using (var conn = _db.Connect())
			using (var cmd = new SqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@MaHDN", ct.MaHDN);
				cmd.Parameters.AddWithValue("@MaHang", ct.MaHang);
				cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
				cmd.Parameters.AddWithValue("@DonGia", ct.DonGia);
				cmd.Parameters.AddWithValue("@ThanhTien", ct.ThanhTien);
				return cmd.ExecuteNonQuery();
			}
		}

		public int Delete(string maHDN, string maHang)
		{
			string sql = "DELETE FROM tblChiTietHDN WHERE MaHDN = @MaHDN AND MaHang = @MaHang";
			using (var conn = _db.Connect())
			using (var cmd = new SqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@MaHDN", maHDN);
				cmd.Parameters.AddWithValue("@MaHang", maHang);
				return cmd.ExecuteNonQuery();
			}
		}

		private ChiTietHDN Map(SqlDataReader reader)
		{
			return new ChiTietHDN(
				reader["MaHDN"].ToString(),
				reader["MaHang"].ToString(),
				Convert.ToInt32(reader["SoLuong"]),
				Convert.ToDecimal(reader["DonGia"]),
				Convert.ToDecimal(reader["ThanhTien"])
			);
		}
	}
}
