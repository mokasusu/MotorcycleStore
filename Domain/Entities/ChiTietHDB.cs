using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quan_ly_ban_xe_may_2025.Domain.Entities
{
    public class ChiTietHDB
    {
        public string MaDDH { get; set; }
        public string MaHang { get; set; }
        public int SoLuong { get; set; }
        public decimal GiamGia { get; set; }
        public decimal ThanhTien { get; set; }

        public ChiTietHDB() { }
        public ChiTietHDB(string maDDH, string maHang, int soLuong, decimal giamGia, decimal thanhTien)
        {
            MaDDH = maDDH;
            MaHang = maHang;
            SoLuong = soLuong;
            GiamGia = giamGia;
            ThanhTien = thanhTien;
        }
    }
}
