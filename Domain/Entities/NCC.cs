using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quan_ly_ban_xe_may_2025.Domain.Entities
{
    public class NCC
    {
        public string MaNCC { get; set; }
        public string TenNCC { get; set; }
        public string DiaChi { get; set; }
        public string SDT { get; set; }

        public NCC() { }
        public NCC(string maNCC, string tenNCC, string diaChi, string sdt)
        {
            MaNCC = maNCC;
            TenNCC = tenNCC;
            DiaChi = diaChi;
            SDT = sdt;
        }
    }
}
