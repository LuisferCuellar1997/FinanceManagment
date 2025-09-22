using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infraestructure.Models;

public partial class TransactionDomain
{
    public TransactionDomain()
    {
        
    }
    public TransactionDomain(long id, Guid userId, int categoryId, decimal amount, DateTime date, string? note, string? paymentMethod)
    {
        Id = id;
        UserId = userId;
        CategoryId = categoryId;
        Amount = amount;
        Date = date;
        Note = note;
        PaymentMethod = paymentMethod;
    }

    public long Id { get; set; }

    public Guid UserId { get; set; }

    public int CategoryId { get; set; }

    public decimal Amount { get; set; }

    public DateTime Date { get; set; }

    public string? Note { get; set; }

    public string? PaymentMethod { get; set; }


}
