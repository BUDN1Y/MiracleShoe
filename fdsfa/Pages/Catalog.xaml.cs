using Microsoft.EntityFrameworkCore;
using MiracleShoe.Models;
using MiracleShoe.ModelsDB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MiracleShoe.Pages
{
    /// <summary>
    /// Логика взаимодействия для Catalog.xaml
    /// </summary>
    public partial class Catalog : Page, INotifyPropertyChanged
    {
        string puthImage = "/Resources/";
        string puthImageError = "/Resources/picture.png";

        bool isGuest = User.Instance.isGuest;
        bool isLoaded = false;

        MiracleShoeDbContext context = new MiracleShoeDbContext();
        List<DataGridCatalog> catalog = new List<DataGridCatalog>();
        List<DataGridCatalog> catalogBuffer = new List<DataGridCatalog>();
        List<OrderInfo> orderInfos;

        string[] categoriyCMBNames = new string[] { "Все категории", "Детская обувь", "Женская обувь", "Мужская обувь" };
        string[] sortingCMBName = new string[] { "Без фильтра", "По возрастанию", "По убыванию" };

        private int _totalNumberItems;
        public int totalNumberItems
        {
            get
            {
                return _totalNumberItems;
            }
            set
            {
                _totalNumberItems = value;
                OnPropertyChanged(nameof(totalNumberItems));
            }
        }

        public Catalog()
        {
            InitializeComponent();

            Loaded += ShoeСatalog_Loaded;
            DataContext = this;
            User.Instance.currentHeadingPage = "Каталог обуви";
            var user = User.Instance.GetUserData();

            if (!isGuest)
            {
                passageOrders.Visibility = Visibility.Visible;
                filter.Visibility = Visibility.Visible;
            }
            else
            {
                passageOrders.Visibility = Visibility.Collapsed;
                filter.Visibility = Visibility.Collapsed;
            }

            if (user != null)
            {
                if (user.roleName == "Администратор" || user.roleName == "Менеджер")
                {
                    viewingCustomerOrder.Visibility = Visibility.Visible;
                }
                else
                {
                    viewingCustomerOrder.Visibility = Visibility.Collapsed;
                }
            }

            for (int i = 0; i < categoriyCMBNames.Length; i++)
            {
                categoriyCMB.Items.Add(categoriyCMBNames[i]);
            }
            categoriyCMB.SelectedIndex = 0;

            for (int i = 0; i < sortingCMBName.Length; i++)
            {
                sortingCMB.Items.Add(sortingCMBName[i]);
            }
            sortingCMB.SelectedIndex = 0;

            CreateListProducts();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private void ShoeСatalog_Loaded(object sender, RoutedEventArgs e)
        {
            isLoaded = true;
        }
        private async void CreateListProducts()
        {
            orderInfos = await context.Orders.Select(x => new OrderInfo
            {
                productId = x.ProductStock.Product.Id,
                orderDate = x.OrderDate
            }).ToListAsync();


            var catalogProductsResponse = await context.ProductsStocks
                .GroupBy(x => x.ProductId)
                .Select(x => new
                {
                    productId = x.First().ProductId,
                    stockId = x.First().Id,
                    image = x.First().Product.Image,
                    name = x.First().Product.Name,
                    description = x.First().Product.Description,
                    category = x.First().Product.Category.Category1,
                    manufacturer = x.First().Product.Manufacturer.Manufacturer1,
                    structure = x.First().Product.Structure,
                    totalStock = x.Sum(s => s.AvailableOrder),
                    basePrice = x.First().Product.Price,
                    sizes = x.Select(s => new SizesAndCount
                    {
                        productStockId = s.Id,
                        size = s.Sizes.Size1,
                        availableOrder = s.AvailableOrder
                    }).ToList(),

                }).ToListAsync();

            DateOnly currentDate = DateOnly.FromDateTime(DateTime.Now);
            DateOnly firstDayCurrentMonth = new DateOnly(currentDate.Year, currentDate.Month, 1);
            DateOnly firstDayPreviousMonth = firstDayCurrentMonth.AddMonths(-1);

            var catalogProducts = catalogProductsResponse
                .Select(x =>
                {
                    bool hadOrdersPreviousMonth = orderInfos
           .Where(q => q.productId == x.productId)
           .Any(q => q.orderDate >= firstDayPreviousMonth
                  && q.orderDate < firstDayCurrentMonth);


                    return new DataGridCatalog
                    {
                        imageSource = string.IsNullOrWhiteSpace(x.image)
                        ? puthImageError
                        : $"{puthImage}{x.image.Trim()}",
                        nameProduct = x.name,
                        description = x.description,
                        categoriy = x.category,
                        manufactire = x.manufacturer,
                        structure = x.structure,
                        countBackground = x.totalStock > 5 ? "White" : "#FF8080",
                        countForeground = x.totalStock > 5 ? "Green" : "#FF4444",
                        countText = x.totalStock > 5 ? "Много" : "Мало",
                        price = (hadOrdersPreviousMonth) ? x.basePrice : x.basePrice * 0.75,
                        sizes = x.sizes.ToList()
                    };


                }).ToList();

            catalog = catalogProducts.ToList();
            catalogBuffer = catalog.ToList();
            totalNumberItems = catalogBuffer.Count;
            dataGridMain.ItemsSource = catalog;

        }

        private void FilterListProducts()
        {
            bool isSearch = false;
            bool isCategoriyCMB = false;
            bool isSortingCMB = false;

            if (!isGuest)
            {
                if (searchNameOrDescription.Text != "")
                {
                    catalogBuffer = catalog.Where(x => x.nameProduct.Contains(searchNameOrDescription.Text.Trim(), StringComparison.OrdinalIgnoreCase) ||
                                                      x.description.Contains(searchNameOrDescription.Text.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
                    dataGridMain.ItemsSource = catalogBuffer;

                    isSearch = true;
                }
                else
                {
                    catalogBuffer = catalog.ToList();
                }

                if (categoriyCMB.SelectedIndex != 0)
                {
                    catalogBuffer = catalogBuffer.Where(x => x.categoriy.Contains(categoriyCMBNames[categoriyCMB.SelectedIndex], StringComparison.OrdinalIgnoreCase)).ToList();
                    isCategoriyCMB = true;
                }
                else
                {
                    catalogBuffer = catalogBuffer.ToList();
                }

                if (sortingCMB.SelectedIndex != 0)
                {
                    if (sortingCMB.SelectedIndex == 1)
                    {
                        catalogBuffer = catalogBuffer.OrderBy(x => x.price).ToList();
                    }
                    else
                    {
                        catalogBuffer = catalogBuffer.OrderByDescending(x => x.price).ToList();
                    }
                    isSortingCMB = true;
                }
                else
                {
                    catalogBuffer = catalogBuffer.ToList();
                }

                if (!isSearch && !isCategoriyCMB && !isSortingCMB)
                {
                    catalogBuffer = catalog.ToList();
                }

                totalNumberItems = catalogBuffer.Count;
                dataGridMain.ItemsSource = catalogBuffer;
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Navigate.mainFrame.Navigate(new Authorization());
        }

        private void Filte_Click(object sender, EventArgs e)
        {
            if (isLoaded)
            {
                FilterListProducts();
            }
        }

        private void dataGridMain_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DataGrid dataGrid = (DataGrid)sender;
            DataGridCatalog selectedItem = (DataGridCatalog)dataGrid.CurrentItem;


            if (!isGuest)
            {
                Navigate.mainCatalogFrame.Navigate(new ProductDesign(selectedItem));
            }
            else
            {
                MessageBox.Show("Чтобы оформить заказ, вам нужно авторизоваться.", "Ошибка доступа", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void NexetSelectedOrders_Click(object sender, RoutedEventArgs e)
        {          
                Navigate.mainCatalogFrame.Navigate(new OrdersUserPage());
        }
    
        private void ViewingCustomerOrders_Click(object sender, RoutedEventArgs e)
        {
            Navigate.mainCatalogFrame.Navigate(new ViewingCustomerOrdersPage());
        }
    }
}
