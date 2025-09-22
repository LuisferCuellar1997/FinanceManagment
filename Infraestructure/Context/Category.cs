using System;
using System.Collections.Generic;

namespace Infraestructure.Context;

public partial class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public byte Type { get; set; }

    public string? ColorHex { get; set; }

    public Guid? UserId { get; set; }

    public virtual ICollection<Budget> Budgets { get; set; } = new List<Budget>();

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public virtual User? User { get; set; }
}
