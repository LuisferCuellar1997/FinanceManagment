using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Domain
{
    public class UserDomain
    {
        public Guid Id { get; set; }

        public string Email { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;

        public UserDomain() { }
        public UserDomain(Guid id, string email, string password)
        {
            Id = id;
            Email = email;
            PasswordHash = password;
        }
    }
}
