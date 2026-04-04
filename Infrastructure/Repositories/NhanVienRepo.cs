using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025.Infrastructure.Repositories
{
	public class NhanVienRepo
	{
		private readonly DBConnection _db = new DBConnection();

		public List<NhanVien> GetAll()
		{
			var result = new List<NhanVien>();
			string sql = "SELECT * FROM tblNhanVien";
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

		public NhanVien GetById(string maNV)
		{
			string sql = "SELECT * FROM tblNhanVien WHERE MaNV = @MaNV";
			using (var conn = _db.Connect())
			using (var cmd = new SqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@MaNV", maNV);
				using (var reader = cmd.ExecuteReader())
				{
					if (reader.Read())
						return Map(reader);
				}
			}
			return null;
		}

		public int Insert(NhanVien nv)
		{
			string sql = @"INSERT INTO tblNhanVien (MaNV, TenNV, GioiTinh, DiaChi, DienThoai, NgaySinh, MaCV, LuongThang) VALUES (@MaNV, @TenNV, @GioiTinh, @DiaChi, @SDT, @NgaySinh, @MaCV, @LuongThang)";
			using (var conn = _db.Connect())
			using (var cmd = new SqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@MaNV", nv.MaNV);
				cmd.Parameters.AddWithValue("@TenNV", nv.TenNV);
				cmd.Parameters.AddWithValue("@GioiTinh", nv.GioiTinh);
				cmd.Parameters.AddWithValue("@DiaChi", nv.DiaChi);
				cmd.Parameters.AddWithValue("@SDT", nv.SDT);
				cmd.Parameters.AddWithValue("@NgaySinh", nv.NgaySinh);
				cmd.Parameters.AddWithValue("@MaCV", nv.MaCV);
				cmd.Parameters.AddWithValue("@LuongThang", nv.LuongThang);
				return cmd.ExecuteNonQuery();
			}
		}

		public int Update(NhanVien nv)
		{
			string sql = @"UPDATE tblNhanVien SET TenNV = @TenNV, GioiTinh = @GioiTinh, DiaChi = @DiaChi, DienThoai = @SDT, NgaySinh = @NgaySinh, MaCV = @MaCV, LuongThang = @LuongThang WHERE MaNV = @MaNV";
			using (var conn = _db.Connect())
			using (var cmd = new SqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@MaNV", nv.MaNV);
				cmd.Parameters.AddWithValue("@TenNV", nv.TenNV);
				cmd.Parameters.AddWithValue("@GioiTinh", nv.GioiTinh);
				cmd.Parameters.AddWithValue("@DiaChi", nv.DiaChi);
				cmd.Parameters.AddWithValue("@SDT", nv.SDT);
				cmd.Parameters.AddWithValue("@NgaySinh", nv.NgaySinh);
				cmd.Parameters.AddWithValue("@MaCV", nv.MaCV);
				cmd.Parameters.AddWithValue("@LuongThang", nv.LuongThang);
				return cmd.ExecuteNonQuery();
			}
		}

		public int Delete(string maNV)
		{
			string sql = "DELETE FROM tblNhanVien WHERE MaNV = @MaNV";
			using (var conn = _db.Connect())
			using (var cmd = new SqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@MaNV", maNV);
				return cmd.ExecuteNonQuery();
			}
		}

		public List<NhanVien> Search(string field, string keyword)
		{
			var result = new List<NhanVien>();
			string sql = $"SELECT * FROM tblNhanVien WHERE {field} LIKE @kw";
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

		private NhanVien Map(SqlDataReader reader)
		{
			return new NhanVien(
				reader["MaNV"].ToString(),
				reader["TenNV"].ToString(),
				reader["GioiTinh"].ToString(),
				reader["DiaChi"].ToString(),
				reader["DienThoai"].ToString(),
				Convert.ToDateTime(reader["NgaySinh"]),
				reader["MaCV"].ToString(),
				Convert.ToDecimal(reader["LuongThang"])
			);
		}
	}
}
