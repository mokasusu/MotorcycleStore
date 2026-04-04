using System;
using System.Collections.Generic;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Repositories;

namespace Quan_ly_ban_xe_may_2025.Application.Services
{
	public class NhanVienService
	{
		private readonly NhanVienRepo _repo = new NhanVienRepo();

		public List<NhanVien> GetAll() => _repo.GetAll();
		public NhanVien GetById(string maNV) => _repo.GetById(maNV);
		public int Insert(NhanVien nv) => _repo.Insert(nv);
		public int Update(NhanVien nv) => _repo.Update(nv);
		public int Delete(string maNV) => _repo.Delete(maNV);
		public List<NhanVien> Search(string field, string keyword) => _repo.Search(field, keyword);

		// Validation logic
		public bool Validate(NhanVien nv, out string error)
		{
			error = string.Empty;
			if (string.IsNullOrWhiteSpace(nv.MaNV)) { error = "Mã NV không được để trống"; return false; }
			if (string.IsNullOrWhiteSpace(nv.TenNV)) { error = "Tên NV không được để trống"; return false; }
			if (string.IsNullOrWhiteSpace(nv.DiaChi)) { error = "Địa chỉ không được để trống"; return false; }
			if (string.IsNullOrWhiteSpace(nv.SDT)) { error = "Số điện thoại không được để trống"; return false; }
			if (!IsPhoneNumber(nv.SDT)) { error = "Số điện thoại không hợp lệ"; return false; }
			if (nv.LuongThang < 0) { error = "Lương tháng không hợp lệ"; return false; }
			if (nv.NgaySinh > DateTime.Now) { error = "Ngày sinh không hợp lệ"; return false; }
			return true;
		}

		private bool IsPhoneNumber(string sdt)
		{
			// Simple check: 10-11 digits, all numeric
			return !string.IsNullOrEmpty(sdt) && sdt.Length >= 9 && sdt.Length <= 12 && long.TryParse(sdt, out _);
		}
	}
}
