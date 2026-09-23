using System;
using System.Collections.Generic;

namespace MiracleShoe.ModelsDB;

public partial class Product
{
    public int Id { get; set; }

    public int? CategoryId { get; set; }

    public int? SubCategoryId { get; set; }

    public string? Image { get; set; }

    public string Name { get; set; } = null!;

    public int ManufacturerId { get; set; }

    public string? Description { get; set; }

    public string? Structure { get; set; }

    public int Price { get; set; }

    public virtual Category? Category { get; set; }

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual ICollection<ProductsStock> ProductsStocks { get; set; } = new List<ProductsStock>();

    public virtual SubCategory? SubCategory { get; set; }
}
