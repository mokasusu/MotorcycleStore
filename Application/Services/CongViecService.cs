using System.Collections.Generic;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Repositories;

namespace Quan_ly_ban_xe_may_2025.Application.Services
{
    public class CongViecService
    {
        private readonly CongViecRepo _repo = new CongViecRepo();

        public List<CongViec> GetAll() => _repo.GetAll();
        public CongViec GetById(string maCV) => _repo.GetById(maCV);
        public int Insert(CongViec cv) => _repo.Insert(cv);
        public int Update(CongViec cv) => _repo.Update(cv);
        public int Delete(string maCV) => _repo.Delete(maCV);
    }
}
