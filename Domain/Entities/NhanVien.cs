using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quan_ly_ban_xe_may_2025.Domain.Entities
{
    public class NhanVien
    {
        public string MaNV { get; private set; }
        public string TenNV { get; private set; }
        public string GioiTinh { get; private set; }
        public string DiaChi { get; private set; }
        public string SDT { get; private set; }
        public DateTime NgaySinh { get; private set; }
        public string MaCV { get; private set; }
        public decimal LuongThang { get; private set; }

        public NhanVien() { }
        public NhanVien(string maNV, string tenNV, string gioiTinh, string diaChi, string sdt, DateTime ngaySinh, string maCV, decimal luongThang)
        {
            MaNV = maNV;
            TenNV = tenNV;
            GioiTinh = gioiTinh;
            DiaChi = diaChi;
            SDT = sdt;
            NgaySinh = ngaySinh;
            MaCV = maCV;
            LuongThang = luongThang;
        }
    }
}
