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
        public string userName { get; set; }
        public string userRole { get; set; }
        public List<OrdersUserData> orders { get; set; }
        UserData user;
        UserData? addOrderUser;
        MiracleShoeDbContext context = new MiracleShoeDbContext();
        public OrdersUserPage()
        {
            InitializeComponent();
            DataContext = this;

            orders = OrdersUser.Instance.GetOrdersUser().ToList();
            dataGridMain.ItemsSource = orders;

            user = User.Instance.GetUserData();
            addOrderUser = AddOrderUser.Instance.GetUserData();
            userName = $"{user.name} {user.surname} {user.patronymic}";
            userRole = $"{user.roleName}";
        }

        private void BackPage_Click(object sender, RoutedEventArgs e)
        {
            ShoeСatalog.ClearFocus();
            Navigate.mainFrame.GoBack();
        }

        private void dataGridMain_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DataGrid dataGrid = (DataGrid)sender;
            OrdersUserData selectedItem = (OrdersUserData)dataGrid.CurrentItem;

            MessageBoxResult result = MessageBox.Show("Удалить данный товар?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                if (orders.Any(x => x.productStockId == selectedItem.productStockId))
                {
                    OrdersUser.Instance.DeleteOrdersUser(selectedItem);
                    MessageBox.Show("Этот товар был удален из заказов");
                    UpdateDataGrid();
                }
                else
                {
                    MessageBox.Show("У вас нет такого товара");
                }
            }
            else
            {
                return;
            }

        }

        private async void Order_Click(object sender, RoutedEventArgs e)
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
            MessageBox.Show($"Ваш заказ сформерован!");
        }

        private void UpdateDataGrid()
        {
            orders = OrdersUser.Instance.GetOrdersUser().ToList();
            dataGridMain.ItemsSource = orders;
        }
    }
}
