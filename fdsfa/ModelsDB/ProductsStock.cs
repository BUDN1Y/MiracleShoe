using System;
using System.Collections.Generic;

namespace MiracleShoe.ModelsDB;

public partial class ProductsStock
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int? SizesId { get; set; }

    public int AvailableOrder { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Product Product { get; set; } = null!;

    public virtual Size? Sizes { get; set; }
}
