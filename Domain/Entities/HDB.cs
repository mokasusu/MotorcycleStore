using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quan_ly_ban_xe_may_2025.Domain.Entities
{
    public class HDB
    {
        public string MaDDH { get; set; }
        public string MaNV { get; set; }
        public string MaKH { get; set; }
        public DateTime NgayMua { get; set; }
        public decimal Thue { get; set; }
        public decimal TongTien { get; set; }

        public HDB() { }
        public HDB(string maDDH, string maNV, string maKH, DateTime ngayMua, decimal thue, decimal tongTien)
        {
            MaDDH = maDDH;
            MaNV = maNV;
            MaKH = maKH;
            NgayMua = ngayMua;
            Thue = thue;
            TongTien = tongTien;
        }
    }
}
