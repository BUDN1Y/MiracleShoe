using System;
using System.Collections.Generic;

namespace MiracleShoe.ModelsDB;

public partial class NumberOrder
{
    public int Id { get; set; }

    public DateOnly OrderDate { get; set; }

    public int OrderId { get; set; }

    public virtual Order Order { get; set; } = null!;
}
