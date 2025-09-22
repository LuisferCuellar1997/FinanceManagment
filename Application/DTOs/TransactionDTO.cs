using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class TransactionDTO
    {
        public TransactionDTO()
        {
            
        }
        public TransactionDTO(long id, decimal amount, DateTime date, string? categoryName, string? userEmail,string? note, string? paymentMethod)
        {
            Id = id;
            UserEmail = userEmail;
            CategoryName = categoryName;
            Amount = amount;
            Date = date;
            Note = note;
            PaymentMethod = paymentMethod;
        }

        public long Id { get; set; }

        public string? UserEmail { get; set; }

        public string? CategoryName { get; set; }

        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        public string? Note { get; set; }

        public string? PaymentMethod { get; set; }
    }
}
