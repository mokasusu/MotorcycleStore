using System.Collections.Generic;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Repositories;

namespace Quan_ly_ban_xe_may_2025.Application.Services
{
    public class ChiTietHDNService
    {
        private readonly ChiTietHDNRepo _repo = new ChiTietHDNRepo();

        public List<ChiTietHDN> GetByHDN(string maHDN) => _repo.GetByHDN(maHDN);
        public int Insert(ChiTietHDN ct) => _repo.Insert(ct);
        public int Update(ChiTietHDN ct) => _repo.Update(ct);
        public int Delete(string maHDN, string maHang) => _repo.Delete(maHDN, maHang);
    }
}
