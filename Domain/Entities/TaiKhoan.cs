using System;

namespace Quan_ly_ban_xe_may_2025.Domain.Entities
{
    public class TaiKhoan
    {
        public string TenTaiKhoan { get; set; }
        public string MatKhau { get; set; }
        public string Email { get; set; }
        public string HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string QueQuan { get; set; }
        public bool? GioiTinh { get; set; }
        public string SDT { get; set; }

        public TaiKhoan() { }
        public TaiKhoan(string tenTaiKhoan, string matKhau, string email, string hoTen, string QueQuan, DateTime? ngaySinh, bool? gioiTinh, string sdt)
        {
            TenTaiKhoan = tenTaiKhoan;
            MatKhau = matKhau;
            Email = email;
            HoTen = hoTen;
            QueQuan = QueQuan;
            NgaySinh = ngaySinh;
            GioiTinh = gioiTinh;
            SDT = sdt;
        }
    }
}
