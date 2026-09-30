using Microsoft.Identity.Client;
using MiracleShoe.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Media3D;
using System.Xml.Serialization;

namespace MiracleShoe
{
    class OrdersUser
    {
        private static OrdersUser _instance = null!;
        public static OrdersUser Instance
        {
            get
            {
                if (_instance != null)
                {
                    return _instance;
                }
                else
                {
                    _instance = new OrdersUser();
                    return _instance;
                }
            }
        }

        private List<OrdersUserData> _orderProductsUser;

        private OrdersUser()
        {
            _orderProductsUser = new List<OrdersUserData>();
        }

        public List<OrdersUserData> GetOrdersUser()
        {
            return _orderProductsUser.ToList();
        }

        public void SetOrdersUser(OrdersUserData ordersUser)
        {          
            ordersUser.price = ordersUser.price * ordersUser.countOrderProduct;
            
            _orderProductsUser.Add(ordersUser);
        }

        public void PutOrdersUser(OrdersUserData ordersUser)
        {
            var order = _orderProductsUser.FirstOrDefault(x => x.productStockId == ordersUser.productStockId && _orderProductsUser.Any(x => x.size == ordersUser.size));
            if (order != null)
            {
                _orderProductsUser.Remove(order);              
                ordersUser.price = ordersUser.price * ordersUser.countOrderProduct;
                _orderProductsUser.Add(ordersUser);
            }          
        }

        public void DeleteOrdersUser(OrdersUserData ordersUser)
        {
            var order = _orderProductsUser.FirstOrDefault(x => x.productStockId == ordersUser.productStockId);
            if (order != null)
            {
                _orderProductsUser.Remove(order);
            }
        }

        public void AllDeleteOrdersUser()
        {
            _orderProductsUser.Clear();
        }
    }
}
