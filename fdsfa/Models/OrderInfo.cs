//using MiracleShoe.ModelsDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiracleShoe.Models
{
    public class OrderInfo
    {
        public int orderId { get; set; }
        public DateOnly? orderDate { get; set; }
        public int productStockId {  get; set; }
    }
}
