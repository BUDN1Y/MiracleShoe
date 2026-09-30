using System;
using System.Collections.Generic;

namespace MiracleShoe.ModelsDB;

public partial class Order
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ProductStockId { get; set; }

    public int Quantity { get; set; }

    public DateOnly? OrderDate { get; set; }
    public int? OrderBasket { get; set; }

    public virtual ProductsStock ProductStock { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
