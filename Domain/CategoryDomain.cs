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

    public class CategoryDomain
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public byte Type { get; set; }

        public string? ColorHex { get; set; }

        public Guid? UserId { get; set; }
        public CategoryDomain()
        {
            
        }
        public CategoryDomain(int id, string name, byte type, string? colorhex, Guid? userId)
        {
            Id = id; Name = name; Type = type; ColorHex = colorhex; UserId = userId;
        }
    }
}
