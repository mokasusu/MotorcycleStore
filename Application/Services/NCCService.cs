using System.Collections.Generic;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Repositories;

namespace Quan_ly_ban_xe_may_2025.Application.Services
{
    public class NCCService
    {
        private readonly NCCRepo _repo = new NCCRepo();

        public List<NCC> GetAll()
        {
            return _repo.GetAll();
        }

        public NCC GetById(string maNCC)
        {
            return _repo.GetById(maNCC);
        }

        public bool Insert(NCC ncc, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(ncc.MaNCC)) { error = "Mã NCC không được để trống"; return false; }
            if (string.IsNullOrWhiteSpace(ncc.TenNCC)) { error = "Tên NCC không được để trống"; return false; }
            if (string.IsNullOrWhiteSpace(ncc.DiaChi)) { error = "Địa chỉ không được để trống"; return false; }
            if (string.IsNullOrWhiteSpace(ncc.SDT)) { error = "Số điện thoại không được để trống"; return false; }
            // Có thể bổ sung validate số điện thoại, mã NCC duy nhất...
            return _repo.Insert(ncc);
        }

        public bool Update(NCC ncc, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(ncc.MaNCC)) { error = "Mã NCC không được để trống"; return false; }
            if (string.IsNullOrWhiteSpace(ncc.TenNCC)) { error = "Tên NCC không được để trống"; return false; }
            if (string.IsNullOrWhiteSpace(ncc.DiaChi)) { error = "Địa chỉ không được để trống"; return false; }
            if (string.IsNullOrWhiteSpace(ncc.SDT)) { error = "Số điện thoại không được để trống"; return false; }
            return _repo.Update(ncc);
        }

        public bool Delete(string maNCC, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(maNCC)) { error = "Mã NCC không được để trống"; return false; }
            return _repo.Delete(maNCC);
        }
    }
}
