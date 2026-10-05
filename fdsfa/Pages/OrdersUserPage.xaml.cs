using Azure.Identity;
using Microsoft.EntityFrameworkCore;
using MiracleShoe.Models;
using MiracleShoe.ModelsDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace MiracleShoe.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrdersUserPage.xaml
    /// </summary>
    public partial class OrdersUserPage : Page
    {
        List<OrdersUserData> orders;
        UserData? user;
        UserData? addOrderUser;
        MiracleShoeDbContext context = new MiracleShoeDbContext();
        public OrdersUserPage()
        {
            InitializeComponent();
            User.Instance.currentHeadingPage = "Сформированые заказ";
            DataContext = this;

            orders = OrdersUser.Instance.GetOrdersUser();
            dataGridMain.ItemsSource = orders;

            user = User.Instance.GetUserData();
            addOrderUser = AddOrderUser.Instance.GetUserData();

        }


        private async void Order_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Потдвердите сформированный саказ", "Подтверждение изменения", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var allProduct = OrdersUser.Instance.GetOrdersUser();

                List<Order> orders = new List<Order>();

                var productsStocks = await context.ProductsStocks.ToListAsync();

                foreach (var item in allProduct)
                {
                    var stock = productsStocks.FirstOrDefault(x => x.Id == item.productStockId);

                    if (stock == null)
                    {
                        continue;
                    }

                    if (stock.AvailableOrder - item.countOrderProduct > -1)
                    {
                        stock.AvailableOrder -= item.countOrderProduct;
                    }
                    else
                    {
                        stock.AvailableOrder = 0;
                    }
                }

                await context.SaveChangesAsync();
                var orderBasket = await context.Orders.OrderByDescending(o => o.Id).AsNoTracking().FirstOrDefaultAsync();
                int? number;
                if (orderBasket == null)
                {
                    number = 1;
                }
                else
                {
                    number = orderBasket.OrderBasket + 1;
                }

                foreach (var item in allProduct)
                {
                    var el = new Order()
                    {
                        ProductStockId = item.productStockId,
                        UserId = (addOrderUser.id == 0) ? user.id : addOrderUser.id,
                        Quantity = item.countOrderProduct,
                        OrderDate = DateOnly.FromDateTime(DateTime.Now),
                        OrderBasket = number
                    };
                    orders.Add(el);
                }

                await context.Orders.AddRangeAsync(orders);
                await context.SaveChangesAsync();


                OrdersUser.Instance.AllDeleteOrdersUser();
                UpdateDataGrid();
                MessageBox.Show($"Ваш заказ сформерован!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            
        }

        private void UpdateDataGrid()
        {
            orders = OrdersUser.Instance.GetOrdersUser();
            dataGridMain.ItemsSource = orders;
        }

        private void DeleteAll_Click(object sender, RoutedEventArgs e)
        {
            OrdersUser.Instance.AllDeleteOrdersUser();
            UpdateDataGrid();
            MessageBox.Show("Успешно отказались", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
