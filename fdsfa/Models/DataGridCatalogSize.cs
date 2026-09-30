using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiracleShoe.Models
{
    public class DataGridCatalogSize
    {
        public int productId { get; set; }
        public int productsStocksId { get; set; }
        public string? imageSource { get; set; }
        public string nameProduct { get; set; } = null!;
        public string description { get; set; } = null!;
        public string? categoriy { get; set; } = null!;
        public string? manufactire { get; set; } = null!;
        public string structure { get; set; } = null!;
        public double size { get; set; }
        public int quantity { get; set; }
        public double price { get; set; }       
    }
}
