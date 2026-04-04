using System;
using System.Collections.Generic;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Repositories;

namespace Quan_ly_ban_xe_may_2025.Application.Services
{
	public class HDNService
	{
		private readonly HDNRepo _hdnRepo = new HDNRepo();
		private readonly ChiTietHDNRepo _ctRepo = new ChiTietHDNRepo();

		// HDN
		public List<HDN> GetAllHDN() => _hdnRepo.GetAll();
		public HDN GetById(string maHDN) => _hdnRepo.GetById(maHDN);
		public int InsertHDN(HDN hdn) => _hdnRepo.Insert(hdn);
		public int UpdateHDN(HDN hdn) => _hdnRepo.Update(hdn);
		public int DeleteHDN(string maHDN) => _hdnRepo.Delete(maHDN);

		// ChiTietHDN
		public List<ChiTietHDN> GetChiTietByHDN(string maHDN) => _ctRepo.GetByHDN(maHDN);
		public int InsertChiTiet(ChiTietHDN ct) => _ctRepo.Insert(ct);
		public int UpdateChiTiet(ChiTietHDN ct) => _ctRepo.Update(ct);
		public int DeleteChiTiet(string maHDN, string maHang) => _ctRepo.Delete(maHDN, maHang);

		// Business logic: validate HDN
		public bool ValidateHDN(HDN hdn, out string error)
		{
			error = string.Empty;
			if (string.IsNullOrWhiteSpace(hdn.MaHDN)) { error = "Mã hóa đơn không được để trống"; return false; }
			if (string.IsNullOrWhiteSpace(hdn.MaNV)) { error = "Mã nhân viên không được để trống"; return false; }
			if (string.IsNullOrWhiteSpace(hdn.MaNCC)) { error = "Mã nhà cung cấp không được để trống"; return false; }
			if (hdn.NgayNhap > DateTime.Now) { error = "Ngày nhập không hợp lệ"; return false; }
			if (hdn.TongTien < 0) { error = "Tổng tiền không hợp lệ"; return false; }
			return true;
		}

		// Business logic: validate ChiTietHDN
		public bool ValidateChiTiet(ChiTietHDN ct, out string error)
		{
			error = string.Empty;
			if (string.IsNullOrWhiteSpace(ct.MaHDN)) { error = "Mã hóa đơn không được để trống"; return false; }
			if (string.IsNullOrWhiteSpace(ct.MaHang)) { error = "Mã hàng không được để trống"; return false; }
			if (ct.SoLuong <= 0) { error = "Số lượng phải > 0"; return false; }
			if (ct.DonGia < 0) { error = "Đơn giá không hợp lệ"; return false; }
			if (ct.ThanhTien < 0) { error = "Thành tiền không hợp lệ"; return false; }
			return true;
		}

		// Business logic: tính tổng tiền hóa đơn từ chi tiết
		public decimal TinhTongTien(string maHDN)
		{
			var list = _ctRepo.GetByHDN(maHDN);
			decimal sum = 0;
			foreach (var ct in list)
			{
				sum += ct.ThanhTien;
			}
			return sum;
		}
	}
}
