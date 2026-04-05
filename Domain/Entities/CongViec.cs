using System;

namespace Quan_ly_ban_xe_may_2025.Domain.Entities
{
    public class CongViec
    {
        public string MaCV { get; set; }
        public string TenCV { get; set; }
        public decimal LuongThang { get; set; }

        public CongViec() { }
        public CongViec(string maCV, string tenCV, decimal luongThang)
        {
            MaCV = maCV;
            TenCV = tenCV;
            LuongThang = luongThang;
        }
    }
}
