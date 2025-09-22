using System;
using System.Collections.Generic;

namespace Infraestructure.Context;

public partial class Transaction
{
    public long Id { get; set; }

    public Guid UserId { get; set; }

    public int CategoryId { get; set; }

    public decimal Amount { get; set; }

    public DateTime Date { get; set; }

    public string? Note { get; set; }

    public string? PaymentMethod { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
