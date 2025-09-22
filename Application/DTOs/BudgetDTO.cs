using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class BudgetDTO
    {
        public long Id { get; set; }

        public string UserEmail{ get; set; }

        public string CategoryName { get; set; }

        public string Month { get; set; } = null!;

        public decimal Amount { get; set; }

        private BudgetDTO() { }
        public BudgetDTO(long id, string useremail, string categoryname, string month, decimal amount)
        {
            Id = id;
            UserEmail = useremail;
            CategoryName = categoryname;
            Month = month;
            Amount = amount;
        }
    }
}
