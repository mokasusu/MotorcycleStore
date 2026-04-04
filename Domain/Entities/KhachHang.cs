using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quan_ly_ban_xe_may_2025.Domain.Entities
{
    public class KhachHang
    {
        public string MaKH { get; set; }
        public string Ten { get; set; }
        public string DiaChi { get; set; }
        public string SDT { get; set; }

        public KhachHang() { }
        public KhachHang(string maKH, string ten, string diaChi, string sdt)
        {
            MaKH = maKH;
            Ten = ten;
            DiaChi = diaChi;
            SDT = sdt;
        }
    }
}
