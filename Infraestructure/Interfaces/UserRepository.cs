using Application.Repositories;
using Domain;
using Infraestructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Interfaces
{
    public class UserRepository : IUserRepository
    {
        private readonly FinanceDbContext _db;
        public UserRepository(FinanceDbContext db)
        {
            _db = db;
        }
        public async Task<IEnumerable<UserDomain>> GetAllUsers()
        {
            var result= await _db.Users.ToListAsync();
            var users = new List<UserDomain>();
            result.ForEach(x => users.Add(new UserDomain(x.Id, x.Email, x.PasswordHash)));
            return users;
        }

        public async Task<UserDomain> GetUserByEmail(string email)
        {
            var result = await _db.Users.Where(x=>x.Email.ToUpper().Equals(email.ToUpper())).FirstOrDefaultAsync();
            if (result == null) throw new ArgumentException("Couldn't find data");
            return new UserDomain(result.Id,result.Email,result.PasswordHash);
        }
    }
}
