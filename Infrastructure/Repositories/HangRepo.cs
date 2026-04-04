using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025.Infrastructure.Repositories
{
	public class HangRepo
	{
		private readonly DBConnection _db = new DBConnection();

		public List<Hang> GetAll()
		{
			var result = new List<Hang>();
			string sql = "SELECT * FROM tblDMHang";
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

		public Hang GetById(string maHang)
		{
			string sql = "SELECT * FROM tblDMHang WHERE MaHang = @MaHang";
			using (var conn = _db.Connect())
			using (var cmd = new SqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@MaHang", maHang);
				using (var reader = cmd.ExecuteReader())
				{
					if (reader.Read())
						return Map(reader);
				}
			}
			return null;
		}

		public int Update(Hang hang)
		{
			string sql = @"UPDATE tblDMHang SET TenHang = @TenHang, NamSX = @NamSX, DungTichXang = @DungTichXang, PhanKhoi = @PhanKhoi, SoLuong = @SoLuong, DonGiaNhap = @DonGiaNhap, DonGiaBan = @DonGiaBan, ThoiGianBaoHanh = @ThoiGianBaoHanh, MaLoai = @MaLoai, MaMau = @MaMau, MaPhanh = @MaPhanh, MaNuocSX = @MaNuocSX, MaHangSX = @MaHangSX, MaNCC = @MaNCC WHERE MaHang = @MaHang";
			using (var conn = _db.Connect())
			using (var cmd = new SqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@MaHang", hang.MaHang);
				cmd.Parameters.AddWithValue("@TenHang", hang.TenHang);
				cmd.Parameters.AddWithValue("@NamSX", hang.NamSX);
				cmd.Parameters.AddWithValue("@DungTichXang", hang.DungTichBinhXang);
				cmd.Parameters.AddWithValue("@PhanKhoi", hang.PhanKhoi);
				cmd.Parameters.AddWithValue("@SoLuong", hang.SoLuong);
				cmd.Parameters.AddWithValue("@DonGiaNhap", hang.DonGiaNhap);
				cmd.Parameters.AddWithValue("@DonGiaBan", hang.DonGiaBan);
				cmd.Parameters.AddWithValue("@ThoiGianBaoHanh", hang.ThoiGianBaoHanh);
				cmd.Parameters.AddWithValue("@MaLoai", hang.MaLoai);
				cmd.Parameters.AddWithValue("@MaMau", hang.MaMau);
				cmd.Parameters.AddWithValue("@MaPhanh", hang.MaPhanh);
				cmd.Parameters.AddWithValue("@MaNuocSX", hang.MaNuocSX);
				cmd.Parameters.AddWithValue("@MaHangSX", hang.MaHangSX);
				cmd.Parameters.AddWithValue("@MaNCC", hang.MaNcc);
				return cmd.ExecuteNonQuery();
			}
		}

		public int Insert(Hang hang)
		{
			string sql = @"INSERT INTO tblDMHang (MaHang, TenHang, MaLoai, MaHangSX, MaMau, NamSX, MaPhanh, PhanKhoi, DungTichXang, MaNuocSX, SoLuong, DonGiaNhap, DonGiaBan, ThoiGianBaoHanh, MaNCC) VALUES (@MaHang, @TenHang, @MaLoai, @MaHangSX, @MaMau, @NamSX, @MaPhanh, @PhanKhoi, @DungTichXang, @MaNuocSX, @SoLuong, @DonGiaNhap, @DonGiaBan, @ThoiGianBaoHanh, @MaNCC)";
			using (var conn = _db.Connect())
			using (var cmd = new SqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@MaHang", hang.MaHang);
				cmd.Parameters.AddWithValue("@TenHang", hang.TenHang);
				cmd.Parameters.AddWithValue("@MaLoai", hang.MaLoai);
				cmd.Parameters.AddWithValue("@MaHangSX", hang.MaHangSX);
				cmd.Parameters.AddWithValue("@MaMau", hang.MaMau);
				cmd.Parameters.AddWithValue("@NamSX", hang.NamSX);
				cmd.Parameters.AddWithValue("@MaPhanh", hang.MaPhanh);
				cmd.Parameters.AddWithValue("@PhanKhoi", hang.PhanKhoi);
				cmd.Parameters.AddWithValue("@DungTichXang", hang.DungTichBinhXang);
				cmd.Parameters.AddWithValue("@MaNuocSX", hang.MaNuocSX);
				cmd.Parameters.AddWithValue("@SoLuong", hang.SoLuong);
				cmd.Parameters.AddWithValue("@DonGiaNhap", hang.DonGiaNhap);
				cmd.Parameters.AddWithValue("@DonGiaBan", hang.DonGiaBan);
				cmd.Parameters.AddWithValue("@ThoiGianBaoHanh", hang.ThoiGianBaoHanh);
				cmd.Parameters.AddWithValue("@MaNCC", hang.MaNcc);
				return cmd.ExecuteNonQuery();
			}
		}

		public int Delete(string maHang)
		{
			string sql = "DELETE FROM tblDMHang WHERE MaHang = @MaHang";
			using (var conn = _db.Connect())
			using (var cmd = new SqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@MaHang", maHang);
				return cmd.ExecuteNonQuery();
			}
		}

		// Lookup methods for ComboBox data
		public DataTable GetLookup(string tableName)
		{
			string sql = $"SELECT * FROM {tableName}";
			using (var conn = _db.Connect())
			using (var adapter = new SqlDataAdapter(sql, conn))
			{
				var dt = new DataTable();
				adapter.Fill(dt);
				return dt;
			}
		}

		public int UpdateSoLuong(string maHang, int soLuongTru)
		{
			string sql = "UPDATE tblDMHang SET SoLuong = SoLuong - @SoLuongTru WHERE MaHang = @MaHang";
			using (var conn = _db.Connect())
			using (var cmd = new SqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@SoLuongTru", soLuongTru);
				cmd.Parameters.AddWithValue("@MaHang", maHang);
				return cmd.ExecuteNonQuery();
			}
		}

		// Helper: Map SqlDataReader to Hang
		private Hang Map(SqlDataReader reader)
		{
			return new Hang(
				reader["MaHang"].ToString(),
				reader["TenHang"].ToString(),
				reader["MaLoai"].ToString(),
				reader["MaHangSX"].ToString(),
				reader["MaMau"].ToString(),
				Convert.ToInt32(reader["NamSX"]),
				reader["MaPhanh"].ToString(),
				Convert.ToInt32(reader["PhanKhoi"]),
				Convert.ToDecimal(reader["DungTichXang"]),
				reader["MaNuocSX"].ToString(),
				Convert.ToInt32(reader["SoLuong"]),
				Convert.ToDecimal(reader["DonGiaNhap"]),
				Convert.ToDecimal(reader["DonGiaBan"]),
				Convert.ToInt32(reader["ThoiGianBaoHanh"]),
				reader["MaNCC"].ToString()
			);
		}
	}
}
