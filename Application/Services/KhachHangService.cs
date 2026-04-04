using System;
using System.Collections.Generic;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Repositories;

namespace Quan_ly_ban_xe_may_2025.Application.Services
{
	public class KhachHangService
	{
		private readonly KhachHangRepo _repo = new KhachHangRepo();

		public List<KhachHang> GetAll() => _repo.GetAll();
		public KhachHang GetById(string maKH) => _repo.GetById(maKH);
		public int Insert(KhachHang kh) => _repo.Insert(kh);
		public int Update(KhachHang kh) => _repo.Update(kh);
		public int Delete(string maKH) => _repo.Delete(maKH);
		public List<KhachHang> Search(string field, string keyword) => _repo.Search(field, keyword);

		// Validation logic
		public bool Validate(KhachHang kh, out string error)
		{
			error = string.Empty;
			if (string.IsNullOrWhiteSpace(kh.MaKH)) { error = "Mã khách không được để trống"; return false; }
			if (string.IsNullOrWhiteSpace(kh.Ten)) { error = "Tên khách không được để trống"; return false; }
			if (string.IsNullOrWhiteSpace(kh.DiaChi)) { error = "Địa chỉ không được để trống"; return false; }
			if (string.IsNullOrWhiteSpace(kh.SDT)) { error = "Số điện thoại không được để trống"; return false; }
			if (!IsPhoneNumber(kh.SDT)) { error = "Số điện thoại không hợp lệ"; return false; }
			return true;
		}

		private bool IsPhoneNumber(string sdt)
		{
			// Simple check: 10-11 digits, all numeric
			return !string.IsNullOrEmpty(sdt) && sdt.Length >= 9 && sdt.Length <= 12 && long.TryParse(sdt, out _);
		}
	}
}
