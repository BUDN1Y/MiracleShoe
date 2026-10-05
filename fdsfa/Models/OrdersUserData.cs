using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiracleShoe.Models
{
    public class OrdersUserData
    {
        public int orderId {  get; set; }
        public int numberOrderId { get; set; }
        public DateOnly orderDate {  get; set; }
        public int productStockId {  get; set; }
        public string productName { get; set; } = null!;
        public double size { get; set; }
        public double price { get; set; }
        public int countOrderProduct {  get; set; }
        public string? puthImageProduct {  get; set; }    
    }
}

