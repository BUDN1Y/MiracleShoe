using System;
using System.Collections.Generic;

namespace MiracleShoe.ModelsDB;

public partial class Size
{
    public int Id { get; set; }

    public double Size1 { get; set; }

    public virtual ICollection<ProductsStock> ProductsStocks { get; set; } = new List<ProductsStock>();
}
