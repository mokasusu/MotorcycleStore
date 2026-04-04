using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quan_ly_ban_xe_may_2025.Domain.Entities
{
    public class Hang
    {
        public string MaHang { get; private set; }
        public string TenHang { get; private set; }
        public string MaLoai { get; private set; }
        public string MaHangSX { get; private set; }
        public string MaMau { get; private set; }
        public int NamSX { get; private set; }
        public string MaPhanh { get; private set; }
        public string MaNcc { get; private set; }
        public int PhanKhoi { get; private set; }
        public decimal DungTichBinhXang { get; private set; }
        public string MaNuocSX { get; private set; }
        public int SoLuong { get; private set; }
        public decimal DonGiaNhap { get; private set; }
        public decimal DonGiaBan { get; private set; }
        public int ThoiGianBaoHanh { get; private set; }

        public Hang() { }
        public Hang(string maHang, string tenHang, string maLoai, string maHangSX, string maMau, int namSX, string maPhanh, int phanKhoi, decimal dungTichBinhXang, string maNuocSX, int soLuong, decimal donGiaNhap, decimal donGiaBan, int thoiGianBaoHanh, string maNCC)
        {
            MaHang = maHang;
            TenHang = tenHang;
            MaLoai = maLoai;
            MaHangSX = maHangSX;
            MaMau = maMau;
            NamSX = namSX;
            MaPhanh = maPhanh;
            MaNcc = maNCC;
            PhanKhoi = phanKhoi;
            DungTichBinhXang = dungTichBinhXang;
            MaNuocSX = maNuocSX;
            SoLuong = soLuong;
            DonGiaNhap = donGiaNhap;
            DonGiaBan = donGiaBan;
            ThoiGianBaoHanh = thoiGianBaoHanh;
        }
    }
}
