using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025.Infrastructure.Repositories
{
	public class KhachHangRepo
	{
		private readonly DBConnection _db = new DBConnection();

		public List<KhachHang> GetAll()
		{
			var result = new List<KhachHang>();
			string sql = "SELECT * FROM tblKhachHang";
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

		public KhachHang GetById(string maKH)
		{
			string sql = "SELECT * FROM tblKhachHang WHERE MaKhach = @MaKH";
			using (var conn = _db.Connect())
			using (var cmd = new SqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@MaKH", maKH);
				using (var reader = cmd.ExecuteReader())
				{
					if (reader.Read())
						return Map(reader);
				}
			}
			return null;
		}

		public int Insert(KhachHang kh)
		{
			string sql = @"INSERT INTO tblKhachHang (MaKhach, TenKhach, DiaChi, DienThoai) VALUES (@MaKH, @Ten, @DiaChi, @SDT)";
			using (var conn = _db.Connect())
			using (var cmd = new SqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@MaKH", kh.MaKH);
				cmd.Parameters.AddWithValue("@Ten", kh.Ten);
				cmd.Parameters.AddWithValue("@DiaChi", kh.DiaChi);
				cmd.Parameters.AddWithValue("@SDT", kh.SDT);
				return cmd.ExecuteNonQuery();
			}
		}

		public int Update(KhachHang kh)
		{
			string sql = @"UPDATE tblKhachHang SET TenKhach = @Ten, DiaChi = @DiaChi, DienThoai = @SDT WHERE MaKhach = @MaKH";
			using (var conn = _db.Connect())
			using (var cmd = new SqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@MaKH", kh.MaKH);
				cmd.Parameters.AddWithValue("@Ten", kh.Ten);
				cmd.Parameters.AddWithValue("@DiaChi", kh.DiaChi);
				cmd.Parameters.AddWithValue("@SDT", kh.SDT);
				return cmd.ExecuteNonQuery();
			}
		}

		public int Delete(string maKH)
		{
			string sql = "DELETE FROM tblKhachHang WHERE MaKhach = @MaKH";
			using (var conn = _db.Connect())
			using (var cmd = new SqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@MaKH", maKH);
				return cmd.ExecuteNonQuery();
			}
		}

		public List<KhachHang> Search(string field, string keyword)
		{
			var result = new List<KhachHang>();
			string sql = $"SELECT * FROM tblKhachHang WHERE {field} LIKE @kw";
			using (var conn = _db.Connect())
			using (var cmd = new SqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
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

		private KhachHang Map(SqlDataReader reader)
		{
			return new KhachHang(
				reader["MaKhach"].ToString(),
				reader["TenKhach"].ToString(),
				reader["DiaChi"].ToString(),
				reader["DienThoai"].ToString()
			);
		}
	}
}
