using System.Collections.Generic;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Repositories;
using Quan_ly_ban_xe_may_2025.Application.DTOs;

namespace Quan_ly_ban_xe_may_2025.Application.Services
{
    public static class ThongSoService
    {
        public static List<ComboBoxDTO> GetTheLoaiComboBoxItems()
        {
            var entities = ThongSoRepo.GetAllLoai();
            var result = new List<ComboBoxDTO>();
            foreach (var item in entities)
            {
                result.Add(new ComboBoxDTO
                {
                    Value = item.MaLoai,
                    Display = item.TenLoai
                });
            }
            return result;
        }

        public static List<ComboBoxDTO> GetMauSacComboBoxItems()
        {
            var entities = ThongSoRepo.GetAllMauSac();
            var result = new List<ComboBoxDTO>();
            foreach (var item in entities)
            {
                result.Add(new ComboBoxDTO
                {
                    Value = item.MaMau,
                    Display = item.TenMau
                });
            }
            return result;
        }

        public static List<ComboBoxDTO> GetNuocSXComboBoxItems()
        {
            var entities = ThongSoRepo.GetAllNuocSX();
            var result = new List<ComboBoxDTO>();
            foreach (var item in entities)
            {
                result.Add(new ComboBoxDTO
                {
                    Value = item.MaNuocSX,
                    Display = item.TenNuocSX
                });
            }
            return result;
        }

        public static List<ComboBoxDTO> GetPhanhXeComboBoxItems()
        {
            var entities = ThongSoRepo.GetAllPhanhXe();
            var result = new List<ComboBoxDTO>();
            foreach (var item in entities)
            {
                result.Add(new ComboBoxDTO
                {
                    Value = item.MaPhanh,
                    Display = item.TenPhanh
                });
            }
            return result;
        }

        public static List<ComboBoxDTO> GetHangSXComboBoxItems()
        {
            var entities = ThongSoRepo.GetAllHangSX();
            var result = new List<ComboBoxDTO>();
            foreach (var item in entities)
            {
                result.Add(new ComboBoxDTO
                {
                    Value = item.MaHangSX,
                    Display = item.TenHangSX
                });
            }
            return result;
        }
    }
}
