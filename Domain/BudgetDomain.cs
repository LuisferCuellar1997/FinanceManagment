using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class BudgetDomain
    {
        public long Id { get; set; }

        public Guid UserId { get; set; }

        public int CategoryId { get; set; }

        public string Month { get; set; } = null!;

        public decimal Amount { get; set; }

        public BudgetDomain() { }
        public BudgetDomain(long id,Guid userId, int categoryId, string month, decimal amount)
        {
            UserId = userId;
            CategoryId = categoryId;
            Month = month;
            Amount = amount;
        }
    }
}
