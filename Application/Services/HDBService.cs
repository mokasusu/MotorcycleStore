using System.Collections.Generic;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Repositories;

namespace Quan_ly_ban_xe_may_2025.Application.Services
{
    public class HDBService
    {
        private readonly HDBRepo _repo = new HDBRepo();

        public List<HDB> GetAll() => _repo.GetAll();
        public HDB GetById(string maHDB) => _repo.GetById(maHDB);
        public int Insert(HDB hdb) => _repo.Insert(hdb);
        public int Update(HDB hdb) => _repo.Update(hdb);
        public int Delete(string maHDB) => _repo.Delete(maHDB);
        public int UpdateTongTien(string maHDB, decimal tongTien) => _repo.UpdateTongTien(maHDB, tongTien);
    }
}
