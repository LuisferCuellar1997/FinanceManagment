using System;
using System.Collections.Generic;

namespace Infraestructure.Context;

public partial class Budget
{
    public long Id { get; set; }

    public Guid UserId { get; set; }

    public int CategoryId { get; set; }

    public string Month { get; set; } = null!;

    public decimal Amount { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
