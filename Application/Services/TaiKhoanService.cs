using System.Collections.Generic;
using Quan_ly_ban_xe_may_2025.Domain.Entities;
using Quan_ly_ban_xe_may_2025.Infrastructure.Repositories;

namespace Quan_ly_ban_xe_may_2025.Application.Services
{
    public class TaiKhoanService
    {
        private readonly TaiKhoanRepo _repo = new TaiKhoanRepo();

        public List<TaiKhoan> GetAll() => _repo.GetAll();
        public TaiKhoan FindByUsername(string username) => _repo.FindByUsername(username);
        public int Insert(TaiKhoan tk) => _repo.Insert(tk);
        public int Update(TaiKhoan tk) => _repo.Update(tk);
        public int Delete(string username) => _repo.Delete(username);
    }
}
