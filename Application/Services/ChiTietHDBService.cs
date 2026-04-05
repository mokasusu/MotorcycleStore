using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Repositories;

namespace Quan_ly_ban_xe_may_2025.Application.Services
{
    public class ChiTietHDBService
    {
        private readonly ChiTietHDBRepo _repo = new ChiTietHDBRepo();
        public int Insert(ChiTietHDB ct) => _repo.Insert(ct);
        public List<ChiTietHDB> GetByMaHDB(string maHDB) => _repo.GetByMaHDB(maHDB);
        public int Delete(string maHDB, string maHang) => _repo.Delete(maHDB, maHang);
        public int DeleteByMaHDB(string maHDB) => _repo.DeleteByMaHDB(maHDB);
    }
}