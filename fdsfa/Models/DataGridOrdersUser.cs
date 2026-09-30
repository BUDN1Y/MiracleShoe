using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiracleShoe.Models
{
    public class DataGridOrdersUser
    {
        public int userId { get; set; }
        public string fio { get; set; }
        public string orderDate { get; set; }
        public List<int> orderId { get; set; }
        public List<int> productSockId { get; set; }
        public List<int> quntity {  get; set; }
        public int? orderBasket {  get; set; } 
    }
}
