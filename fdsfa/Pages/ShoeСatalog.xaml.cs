using Microsoft.EntityFrameworkCore;
using MiracleShoe.Models;
using MiracleShoe.ModelsDB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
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
    /// Логика взаимодействия для ShoeСatalog.xaml
    /// </summary>
    public partial class ShoeСatalog : Page, INotifyPropertyChanged
    {
        string puthImage = "/Resources/";
        string puthImageError = "/Resources/picture.png";

        bool isQuest = false;
        bool isLoaded = false;
        UserData? user;

        MiracleShoeDbContext context = new MiracleShoeDbContext();
        List<DataGridCatalog> catalog = new List<DataGridCatalog>();
        List<DataGridCatalog> catalogBufer = new List<DataGridCatalog>();
        List<OrderInfo> orderInfos;
        public static DataGrid linkGrid;

        string[] categoriyCMBNames = new string[] { "Все категории", "Детская обувь", "Женская обувь", "Мужская обувь" };
        string[] sortingCMBName = new string[] { "Без фильтра", "По возрастанию", "По убыванию" };

        string[] errorMessageText = new string[]
        {
            "У вас нет прав для использования фильтров. Чтобы они стали доступны, авторизуйтесь.",
            "Чтобы оформить заказ, вам нужно авторизоваться.",
            "У вас нет прав нажимать на кнопки. Чтобы они стали доступны, авторизуйтесь."
        };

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

                if (!string.IsNullOrEmpty(userName))
                {
                    ShowMessageWithFadeOut();
                }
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

                if (!string.IsNullOrEmpty(userRole))
                {
                    ShowMessageWithFadeOut();
                }
            }
        }

        private string _errorMessage;
        public string errorMessage
        {
            get
            {
                return _errorMessage;
            }
            set
            {
                _errorMessage = value;
                OnPropertyChanged(nameof(errorMessage));

                if (!string.IsNullOrEmpty(errorMessage))
                {
                    ShowMessageWithFadeOut();
                }
            }
        }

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


        public event PropertyChangedEventHandler? PropertyChanged;

        public ShoeСatalog()
        {
            InitializeComponent();
            Loaded += ShoeСatalog_Loaded;

            DataContext = this;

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

            linkGrid = dataGridMain;

            CreateListProducts();

        }
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void UpdateUser()
        {
            
            user = User.Instance.GetUserData();
            if (user.name == null)
            {
                MessageBox.Show("");
                userNameTB.Visibility = Visibility.Collapsed;
                userRoleTB.Visibility = Visibility.Collapsed;
                userName = "Гость";
                isQuest = true;
            }
            else
            {
                userName = $"{user.surname} {user.name} {user.patronymic}";
                userRole = user.roleName;
            }
        }
        private void ShowMessageWithFadeOut()
        {
            errorMessageTB.BeginAnimation(UIElement.OpacityProperty, null);
            errorMessageTB.Opacity = 1;

            var fadeOut = new DoubleAnimation
            {
                From = 1,
                To = 0,
                BeginTime = TimeSpan.FromSeconds(2),
                Duration = TimeSpan.FromSeconds(0.5)
            };

            errorMessageTB.BeginAnimation(UIElement.OpacityProperty, fadeOut);
        }

        private void ShoeСatalog_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateUser();
            if (userRole == "Администратор" || userRole == "Менеджер")
            {
                viewingCustomerOrder.Visibility = Visibility.Visible;
            }
            else
            {
                viewingCustomerOrder.Visibility = Visibility.Collapsed;
            }       
            isLoaded = true;
        }

        private async void CreateListProducts()
        {
            orderInfos = await context.Orders.Select(x => new OrderInfo
            {
                orderId = x.Id,
                productStockId = x.ProductStockId,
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
                    }).ToList()
                }).ToListAsync();


            var catalogProducts = catalogProductsResponse
                .Select(x => new DataGridCatalog
                {
                    productId = x.productId,
                    productsStocksId = x.stockId,
                    imageSource = string.IsNullOrWhiteSpace(x.image)
                        ? puthImageError
                        : $"{puthImage}{x.image.Trim()}",
                    nameProduct = x.name,
                    description = x.description,
                    categoriy = x.category,
                    manufactire = x.manufacturer,
                    structure = x.structure,
                    countBackground = x.totalStock > 5 ? "White" : "#f5c6cb",
                    countForeground = x.totalStock > 5 ? "Green" : "#FF4444",
                    countText = x.totalStock > 5 ? "Много" : "Мало",
                    price = DiscountFormation(x.basePrice, x.stockId),
                    sizes = x.sizes.ToList()
                }).ToList();


            catalog = catalogProducts.ToList();
            catalogBufer = catalog.ToList();
            totalNumberItems = catalogBufer.Count;
            dataGridMain.ItemsSource = catalog;

        }

        private int DiscountFormation(double price, int productStockId)
        {
            bool isDiscount = false;
            var currentOrderDate = orderInfos;

            DateOnly currentDate = DateOnly.FromDateTime(DateTime.Now);
            DateOnly firstDayCurrentMonth = new DateOnly(currentDate.Year, currentDate.Month, 1);
            DateOnly firstDayPreviousMonth = firstDayCurrentMonth.AddMonths(-1);

            foreach (var item in currentOrderDate)
            {
                if (item.orderDate >= firstDayPreviousMonth && item.orderDate < firstDayCurrentMonth)
                {
                    isDiscount = true;
                }
            }

            if (!isDiscount)
            {
                price = price * 0.75;
            }

            return Convert.ToInt32(price);
        }

        private void FilterListProducts()
        {
            bool isSearch = false;
            bool isCategoriyCMB = false;
            bool isSortingCMB = false;

            if (!isQuest)
            {
                if (searchNameOrDescription.Text != "")
                {
                    catalogBufer = catalog.Where(x => x.nameProduct.Contains(searchNameOrDescription.Text.Trim(), StringComparison.OrdinalIgnoreCase) ||
                                                      x.description.Contains(searchNameOrDescription.Text.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
                    dataGridMain.ItemsSource = catalogBufer;

                    isSearch = true;
                }
                else
                {
                    catalogBufer = catalog.ToList();
                }

                if (categoriyCMB.SelectedIndex != 0)
                {
                    catalogBufer = catalogBufer.Where(x => x.categoriy.Contains(categoriyCMBNames[categoriyCMB.SelectedIndex], StringComparison.OrdinalIgnoreCase)).ToList();
                    isCategoriyCMB = true;
                }
                else
                {
                    catalogBufer = catalogBufer.ToList();
                }

                if (sortingCMB.SelectedIndex != 0)
                {
                    if (sortingCMB.SelectedIndex == 1)
                    {
                        catalogBufer = catalogBufer.OrderBy(x => x.price).ToList();
                    }
                    else
                    {
                        catalogBufer = catalogBufer.OrderByDescending(x => x.price).ToList();
                    }
                    isSortingCMB = true;
                }
                else
                {
                    catalogBufer = catalogBufer.ToList();
                }

                if (!isSearch && !isCategoriyCMB && !isSortingCMB)
                {
                    catalogBufer = catalog.ToList();
                }

                totalNumberItems = catalogBufer.Count;
                dataGridMain.ItemsSource = catalogBufer;
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Navigate.mainFrame.Navigate(new Authorization());
        }

        private void SearchNameOrDescription_TextChanged(object sender, TextChangedEventArgs e)
        {
            IsCheckingQuestFilter();
        }

        private void CategoriyCMB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            IsCheckingQuestFilter();
        }

        private void SortingCMB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            IsCheckingQuestFilter();
        }

        private void IsCheckingQuestFilter()
        {
            if (isLoaded)
            {
                if (!isQuest)
                {
                    FilterListProducts();
                }
                else
                {
                    errorMessage = errorMessageText[0];
                }
            }
        }

        private void dataGridMain_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DataGrid dataGrid = (DataGrid)sender;
            DataGridCatalog selectedItem = (DataGridCatalog)dataGrid.CurrentItem;


            if (!isQuest)
            {
                Navigate.mainFrame.Navigate(new ProductDesign(selectedItem));
            }
            else
            {

                errorMessage = errorMessageText[1];
            }
        }

        private void NexetSelectedOrders_Click(object sender, RoutedEventArgs e)
        {
            if(!isQuest)
            {     
                Navigate.mainFrame.Navigate(new OrdersUserPage());
            }
            else
            {
                errorMessage = errorMessageText[2];
            }
        }

        public static void ClearFocus()
        {
            linkGrid.SelectedItem = null;
            linkGrid.UnselectAll();
            linkGrid.Focus();
        }

        private void ViewingCustomerOrders_Click(object sender, RoutedEventArgs e)
        {
            Navigate.mainFrame.Navigate(new ViewingCustomerOrdersPage());
        }
    }
}
