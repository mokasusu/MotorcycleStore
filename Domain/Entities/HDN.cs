using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quan_ly_ban_xe_may_2025.Domain.Entities
{
    public class HDN
    {
        public string MaHDN { get; set; }
        public string MaNV { get; set; }
        public DateTime NgayNhap { get; set; }
        public string MaNCC { get; set; }
        public decimal TongTien { get; set; }
        public HDN() { }
        public HDN(string maHDN, string maNV, DateTime ngayNhap, string maNCC, decimal tongTien)
        {
            MaHDN = maHDN;
            MaNV = maNV;
            NgayNhap = ngayNhap;
            MaNCC = maNCC;
            TongTien = tongTien;
        }
    }
}
