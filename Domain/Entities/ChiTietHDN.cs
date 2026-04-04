using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quan_ly_ban_xe_may_2025.Domain.Entities
{
    public class ChiTietHDN
    {
        public string MaHDN { get; set; }
        public string MaHang { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }

        public ChiTietHDN() { }
        public ChiTietHDN(string maHDN, string maHang, int soLuong, decimal donGia, decimal thanhTien)
        {
            MaHDN = maHDN;
            MaHang = maHang;
            SoLuong = soLuong;
            DonGia = donGia;
            ThanhTien = thanhTien;
        }
    }
}
