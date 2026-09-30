using Azure.Core;
using Microsoft.EntityFrameworkCore;
using MiracleShoe.Models;
using MiracleShoe.ModelsDB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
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

namespace MiracleShoe.Pages
{
    /// <summary>
    /// Логика взаимодействия для ViewingCustomerOrdersPage.xaml
    /// </summary>
    public partial class ViewingCustomerOrdersPage : Page, INotifyPropertyChanged
    {
        private string _userName;
        public string userName
        {
            get
            {
                return _userName;
            }
            set
            {
                _userName = value;
                OnPropertyChanged(nameof(userName));
            }
        }

        private string _userRole;
        public string userRole
        {
            get
            {
                return _userRole;
            }
            set
            {
                _userRole = value;
                OnPropertyChanged(nameof(userRole));
            }
        }
        MiracleShoeDbContext context = new MiracleShoeDbContext();
        List<DataGridOrdersUser> ordersUserData = new List<DataGridOrdersUser>();
        List<ProductsStock> catalogs = new List<ProductsStock>();
        List<DataGridCatalogSize> catalogSizes = new List<DataGridCatalogSize>();
        List<Product> products = new List<Product>();

        UserData? user;
        string puthImage = "/Resources/";
        string puthImageError = "/Resources/picture.png";


        public event PropertyChangedEventHandler? PropertyChanged;

        public ViewingCustomerOrdersPage()
        {
            InitializeComponent();
            DataContext = this;

            user = User.Instance.GetUserData();
            userName = $"{user.name} {user.surname} {user.patronymic}";
            userRole = user.roleName;


            GetDataUserOrders();




        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private async void GetDataUserOrders()
        {         
            ordersUserData = await context.Orders
                .GroupBy(x => new { x.UserId, x.OrderDate })
                .Select(x => new DataGridOrdersUser
            {
                fio = $"{x.First().User.Name} {x.First().User.Surname} {x.First().User.Patronymic}",
                orderDate = x.First().OrderDate.ToString(),
                orderId = x.Select(o => o.Id).ToList(),
                productSockId = x.Select(o => o.ProductStockId).ToList(),
                quntity = x.Select(o => o.Quantity).ToList()
            }).ToListAsync();

            catalogs = await context.ProductsStocks.Include(x => x.Sizes).Include(x => x.Orders).ToListAsync();
            products = await context.Products.Include(x => x.Category).Include(x => x.SubCategory).Include(x => x.Manufacturer).ToListAsync();

            dataGridMain.ItemsSource = ordersUserData;
        }

        private void BackPage_Click(object sender, RoutedEventArgs e)
        {
            Navigate.mainFrame.GoBack();
        }

        private async void dataGridMain_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DataGrid dataGrid = (DataGrid)sender;
            DataGridOrdersUser selectedItem = (DataGridOrdersUser)dataGrid.CurrentItem;

            dataGridMain.Visibility = Visibility.Collapsed;
            dataGridCatalog.Visibility = Visibility.Visible;

            List<int> idsProductStoc = new List<int>();

            int b;
            for (int i = 0; i < ordersUserData.Count; i++)
            {
                var el = catalogs.Where(x => ordersUserData[i].productSockId.Any(y => y == x.Id)).ToList();
                if(el != null)
                {
                    for (int j = 0; j < el.Count(); j++)
                    {
                        idsProductStoc.Add(el[j].Id);
                    }
                }
            }

            catalogSizes = catalogs.Where(x => idsProductStoc.Any(y => y == x.Id)).Select(x => new DataGridCatalogSize
            {
                productId = x.ProductId,
                productsStocksId = x.Id,
                imageSource = $"{puthImage}{x.Product.Image}",
                nameProduct = x.Product.Name,
                description = x.Product.Description,
                categoriy = x.Product.Category.Category1,
                manufactire = x.Product.Manufacturer.Manufacturer1,
                structure = x.Product.Structure,
                size = x.Sizes.Size1,
                quantity = x.Orders
                          .Where(o => o.ProductStockId == x.Id)
                          .Sum(o => (int?)o.Quantity) ?? 0,
                price = x.Product.Price *
                          (x.Orders
                            .Where(o => o.ProductStockId == x.Id)
                            .Sum(o => (int?)o.Quantity) ?? 0)

            }).ToList();

            dataGridCatalog.ItemsSource = catalogSizes;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            dataGridCatalog.ItemsSource = ordersUserData;
        }
    }
}
