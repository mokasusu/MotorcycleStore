using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quan_ly_ban_xe_may_2025.Domain.Entities
{
    public class Loai
    {
        public string MaLoai { get; set; }
        public string TenLoai { get; set; }

        public Loai() { }
        public Loai(string maLoai, string tenLoai)
        {
            MaLoai = maLoai;
            TenLoai = tenLoai;
        }
    }

    public class MauSac
    {
        public string MaMau { get; set; }
        public string TenMau { get; set; }

        public MauSac() { }
        public MauSac(string maMau, string tenMau)
        {
            MaMau = maMau;
            TenMau = tenMau;
        }
    }

    public class NuocSX
    {
        public string MaNuocSX { get; set; }
        public string TenNuocSX { get; set; }

        public NuocSX() { }
        public NuocSX(string maNuocSX, string tenNuocSX)
        {
            MaNuocSX = maNuocSX;
            TenNuocSX = tenNuocSX;
        }
    }

    public class HangSX
    {
        public string MaHangSX { get; set; }
        public string TenHangSX { get; set; }

        public HangSX() { }
        public HangSX(string maHangSX, string tenHangSX)
        {
            MaHangSX = maHangSX;
            TenHangSX = tenHangSX;
        }
    }

    public class PhanhXe
    {
        public string MaPhanh { get; set; }
        public string TenPhanh { get; set; }

        public PhanhXe() { }
        public PhanhXe(string maPhanh, string tenPhanh)
        {
            MaPhanh = maPhanh;
            TenPhanh = tenPhanh;
        }
    }
}
