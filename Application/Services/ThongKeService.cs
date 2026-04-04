using System;
using System.Data;
using Quan_ly_ban_xe_may_2025.Infrastructure.Repositories;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Repositories;


namespace Quan_ly_ban_xe_may_2025.Application.Services
{
    public class ThongKeService
    {
        private readonly HangRepo _hangRepo = new HangRepo();
        private readonly NCCRepo _nccRepo = new NCCRepo();
        private readonly KhachHangRepo _khRepo = new KhachHangRepo();
        private readonly NhanVienRepo _nvRepo = new NhanVienRepo();
        private readonly HDBRepo _hdbRepo = new HDBRepo();
        private readonly HDNRepo _hdnRepo = new HDNRepo();
        // Thêm các repo khác nếu cần

        public int GetSoLuongSanPham() => _hangRepo.GetAll().Count;
        public int GetSoLuongNhaCungCap() => _nccRepo.GetAll().Count;
        public int GetSoLuongKhachHang() => _khRepo.GetAll().Count;
        public int GetSoLuongNhanVien() => _nvRepo.GetAll().Count;

        // Thống kê doanh thu, chi phí, lợi nhuận theo tháng
        public DataTable GetThongKeDoanhThu(int year)
        {
            // TODO: Triển khai lấy dữ liệu doanh thu, chi phí, lợi nhuận theo tháng từ repo
            throw new NotImplementedException();
        }

        // Thống kê chi phí nhập hàng theo tháng
        public DataTable GetThongKeChiPhi(int year)
        {
            // TODO: Triển khai lấy dữ liệu chi phí nhập hàng theo tháng từ repo
            throw new NotImplementedException();
        }

        // Thống kê sản phẩm: tổng số lượng nhập/bán theo từng sản phẩm, lọc theo tên, mã, khoảng ngày
        public DataTable GetThongKeSanPham(string keyword = null, DateTime? from = null, DateTime? to = null)
        {
            // TODO: Triển khai lấy dữ liệu thống kê sản phẩm từ repo
            throw new NotImplementedException();
        }

        // Thống kê nhân viên: số đơn bán, tổng tiền bán được của từng nhân viên, lọc theo tên, mã, khoảng ngày
        public DataTable GetThongKeNhanVien(string keyword = null, DateTime? from = null, DateTime? to = null)
        {
            // TODO: Triển khai lấy dữ liệu thống kê nhân viên từ repo
            throw new NotImplementedException();
        }

        // Thống kê hóa đơn: lọc theo ngày, giá, loại hóa đơn
        public DataTable GetThongKeHoaDon(string type, DateTime? from = null, DateTime? to = null, decimal? min = null, decimal? max = null)
        {
            // TODO: Triển khai lấy dữ liệu thống kê hóa đơn từ repo
            throw new NotImplementedException();
        }
    }
}
