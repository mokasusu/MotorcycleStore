// HangService: Service layer for Hang (Product) business logic
using System;
using System.Collections.Generic;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Repositories;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025.Application.Services
{
	public class HangService
	{
		private readonly HangRepo _repo = new HangRepo();

		// CRUD operations
		public List<Hang> GetAll() => _repo.GetAll();
		public Hang GetById(string maHang) => _repo.GetById(maHang);
		public int Insert(Hang hang) => _repo.Insert(hang);
		public int Update(Hang hang) => _repo.Update(hang);
		public int Delete(string maHang) => _repo.Delete(maHang);
		public int UpdateSoLuong(string maHang, int soLuongTru) => _repo.UpdateSoLuong(maHang, soLuongTru);

		// Validation logic
		public bool Validate(Hang hang, out string error)
		{
			error = string.Empty;
			if (string.IsNullOrWhiteSpace(hang.MaHang)) { error = "Mã hàng không được để trống"; return false; }
			if (string.IsNullOrWhiteSpace(hang.TenHang)) { error = "Tên hàng không được để trống"; return false; }
			if (string.IsNullOrWhiteSpace(hang.MaLoai)) { error = "Mã loại không được để trống"; return false; }
			if (string.IsNullOrWhiteSpace(hang.MaMau)) { error = "Mã màu không được để trống"; return false; }
			if (string.IsNullOrWhiteSpace(hang.MaPhanh)) { error = "Mã phanh không được để trống"; return false; }
			if (string.IsNullOrWhiteSpace(hang.MaNuocSX)) { error = "Mã nước SX không được để trống"; return false; }
			if (string.IsNullOrWhiteSpace(hang.MaHangSX)) { error = "Mã hãng SX không được để trống"; return false; }
			if (hang.NamSX > DateTime.Now.Year) { error = "Năm sản xuất không hợp lệ"; return false; }
			if (hang.SoLuong < 0) { error = "Số lượng không hợp lệ"; return false; }
			if (hang.DonGiaNhap < 0 || hang.DonGiaBan < 0) { error = "Đơn giá không hợp lệ"; return false; }
			if (hang.ThoiGianBaoHanh < 0) { error = "Thời gian bảo hành không hợp lệ"; return false; }
			return true;
		}

		// Business logic
		public decimal CalcDonGiaBan(decimal donGiaNhap)
		{
			return Math.Round(donGiaNhap * 1.1m, 0);
		}
		// Lookup table fetch for ComboBox
		public System.Data.DataTable GetLookup(string tableName)
		{
			string sql = $"SELECT * FROM {tableName}";
			return DataAccessHelper.GetDataToTable(sql);
		}
	}
}
