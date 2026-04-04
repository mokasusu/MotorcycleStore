using System;

namespace Quan_ly_ban_xe_may_2025.Application.Helpers
{
    public static class CodeHelper
    {
        // Sinh mã hóa đơn bán theo cấu trúc ByyMMddXXX (B: bán, yyMMdd: ngày, XXX: random)
        public static string TaoMaHDB()
        {
            string prefix = "B";
            string date = DateTime.Now.ToString("yyMMdd");
            string random = new Random().Next(1, 1000).ToString("D3");
            return prefix + date + random;
        }

        // Sinh mã hóa đơn nhập theo cấu trúc NyyMMddXXX (N: nhập, yyMMdd: ngày, XXX: random)
        public static string TaoMaHDN()
        {
            string prefix = "N";
            string date = DateTime.Now.ToString("yyMMdd");
            string random = new Random().Next(1, 1000).ToString("D3");
            return prefix + date + random;
        }
    }
}
