using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace MiracleShoe.Models
{
    public class DataGridCatalog
    {
        public int productId { get; set; }
        public int productsStocksId { get; set; }
        public string? imageSource { get; set; }
        public string nameProduct { get; set; } = null!;
        public string description { get; set; } = null!;
        public string? categoriy { get; set; } = null!;
        public string? manufactire { get; set; } = null!;
        public string structure { get; set; } = null!;
        public string countBackground { get; set; } = null!;
        public string countForeground { get; set; } = null!;
        public string countText { get; set; } = null!;
        public List<SizesAndCount> sizes { get; set; } = null!;
        public int quantity { get; set; }
        public double price { get; set; }
    }
}
