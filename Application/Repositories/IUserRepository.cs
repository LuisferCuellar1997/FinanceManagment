using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<UserDomain>> GetAllUsers();
        Task<UserDomain> GetUserByEmail(string email);
    }
}
