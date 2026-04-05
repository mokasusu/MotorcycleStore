using System.Collections.Generic;
using System.Data;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Database;

namespace Quan_ly_ban_xe_may_2025.Infrastructure.Repositories
{
    public static class ThongSoRepo
    {
        public static List<Loai> GetAllLoai()
        {
            var list = new List<Loai>();
            string query = "SELECT MaLoai, TenLoai FROM tblTheLoai";
            DataTable dt = DataAccessHelper.GetDataToTable(query);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Loai
                {
                    MaLoai = row["MaLoai"].ToString(),
                    TenLoai = row["TenLoai"].ToString()
                });
            }
            return list;
        }

        public static List<MauSac> GetAllMauSac()
        {
            var list = new List<MauSac>();
            string query = "SELECT MaMau, TenMau FROM tblMauSac";
            DataTable dt = DataAccessHelper.GetDataToTable(query);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new MauSac
                {
                    MaMau = row["MaMau"].ToString(),
                    TenMau = row["TenMau"].ToString()
                });
            }
            return list;
        }

        public static List<NuocSX> GetAllNuocSX()
        {
            var list = new List<NuocSX>();
            string query = "SELECT MaNuocSX, TenNuocSX FROM tblNuocSX";
            DataTable dt = DataAccessHelper.GetDataToTable(query);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new NuocSX
                {
                    MaNuocSX = row["MaNuocSX"].ToString(),
                    TenNuocSX = row["TenNuocSX"].ToString()
                });
            }
            return list;
        }

        public static List<HangSX> GetAllHangSX()
        {
            var list = new List<HangSX>();
            string query = "SELECT MaHangSX, TenHangSX FROM tblHangSX";
            DataTable dt = DataAccessHelper.GetDataToTable(query);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new HangSX
                {
                    MaHangSX = row["MaHangSX"].ToString(),
                    TenHangSX = row["TenHangSX"].ToString()
                });
            }
            return list;
        }

        public static List<PhanhXe> GetAllPhanhXe()
        {
            var list = new List<PhanhXe>();
            string query = "SELECT MaPhanh, TenPhanh FROM tblPhanhXe";
            DataTable dt = DataAccessHelper.GetDataToTable(query);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new PhanhXe
                {
                    MaPhanh = row["MaPhanh"].ToString(),
                    TenPhanh = row["TenPhanh"].ToString()
                });
            }
            return list;
        }
    }
}
