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
        List<DataGridOrdersUser> ordersUsersData = new List<DataGridOrdersUser>();
        List<ProductsStock> catalogs = new List<ProductsStock>();
        List<DataGridCatalogSize> catalogSizes = new List<DataGridCatalogSize>();
        List<Product> products = new List<Product>();
        DataGridOrdersUser ordersUserData = new DataGridOrdersUser();


        UserData? user;
        string puthImage = "/Resources/";
        string puthImageError = "/Resources/picture.png";
        bool isSeeOrdersUser = false;
        bool isDeleteOrder = false;
        bool isAdmin = false;
        bool isEditDate = false;
        bool isDoubleChallenge = false;

        public event PropertyChangedEventHandler? PropertyChanged;

        public ViewingCustomerOrdersPage()
        {
            InitializeComponent();
            DataContext = this;

            user = User.Instance.GetUserData();
            userName = $"{user.name} {user.surname} {user.patronymic}";
            userRole = user.roleName;
            if (userRole == "Администратор")
            {
                isAdmin = true;

                panelAdminStart.Visibility = Visibility.Visible;
            }

            GetDataUserOrders();




        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private async void GetDataUserOrders()
        {
            ordersUsersData = await context.Orders
                .GroupBy(x => new { x.OrderBasket })
                .Select(x => new DataGridOrdersUser
                {
                    fio = $"{x.First().User.Name} {x.First().User.Surname} {x.First().User.Patronymic}",
                    orderBasket = x.First().OrderBasket,
                    orderDate = x.First().OrderDate.ToString(),
                    orderId = x.Select(o => o.Id).ToList(),
                    productSockId = x.Select(o => o.ProductStockId).ToList(),
                    quntity = x.Select(o => o.Quantity).ToList()
                }).ToListAsync();

            catalogs = await context.ProductsStocks.Include(x => x.Sizes).Include(x => x.Orders).ToListAsync();
            products = await context.Products.Include(x => x.Category).Include(x => x.SubCategory).Include(x => x.Manufacturer).ToListAsync();

            dataGridMain.ItemsSource = ordersUsersData.OrderBy(x => x.orderDate);
        }

        private void BackPage_Click(object sender, RoutedEventArgs e)
        {
            Navigate.mainFrame.GoBack();
        }

        private async void dataGridMain_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DataGrid dataGrid = (DataGrid)sender;

            if (isDoubleChallenge) return;

            if (!isSeeOrdersUser)
            {
                DataGridOrdersUser selectedItem = (DataGridOrdersUser)dataGrid.CurrentItem;
                ordersUserData = selectedItem;

                if (isEditDate)
                {
                    ordersUserData = selectedItem;
                    panelAdminEnd.Visibility = Visibility.Visible;



                }
                else if (isDeleteOrder)
                {
                    MessageBoxResult result = MessageBox.Show("Удалить данный заказ?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        var basketNumbers = ordersUsersData.FirstOrDefault(x => x.orderBasket == selectedItem.orderBasket);


                        var ordersDelete = await context.Orders
                            .Where(x => x.OrderBasket == basketNumbers.orderBasket)
                            .ToListAsync();


                        var productsStock = await context.ProductsStocks.Where(x => basketNumbers.productSockId.Any(y => y == x.Id)).ToListAsync();

                        for (int i = 0; i < productsStock.Count; i++)
                        {
                            productsStock[i].AvailableOrder += basketNumbers.quntity[i];
                        }

                        context.Orders.RemoveRange(ordersDelete);
                        await context.SaveChangesAsync();


                        ordersUsersData.Remove(basketNumbers);
                        isDoubleChallenge = true;
                        dataGridMain.ItemsSource = null;
                        isDoubleChallenge = false;
                        dataGridMain.ItemsSource = ordersUsersData;
                    }

                }
                else
                {
                    dataGridMain.Visibility = Visibility.Collapsed;
                    dataGridCatalog.Visibility = Visibility.Visible;

                    List<int> idsProductStoc = new List<int>();




                    if (ordersUserData != null)   //что бы случайно не нажать по пустому месту
                    {
                        var el = catalogs.Where(x => ordersUserData.productSockId.Any(y => y == x.Id)).ToList();
                        if (el != null)
                        {
                            for (int j = 0; j < el.Count(); j++)
                            {
                                idsProductStoc.Add(el[j].Id);
                            }
                        }
                    }
                    else
                    {
                        return;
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
                    isSeeOrdersUser = true;
                }
            }
            else
            {
                MessageBoxResult result = MessageBox.Show("Удалить данный продукт?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    if (dataGrid.CurrentItem is not DataGridCatalogSize selectedItem)
                        return;

                    int stockProductId = selectedItem.productsStocksId;

         
                    int deleteIndex = ordersUserData.productSockId.FindIndex(x => x == stockProductId);
                    if (deleteIndex == -1)
                    {
                        MessageBox.Show("Позиция не найдена", "Ошибка",
                                        MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    int orderId = ordersUserData.orderId[deleteIndex];

         
                    var product = await context.Orders.FirstAsync(x => x.Id == orderId);
                    context.Orders.Remove(product);

              
                    var editProductStock = await context.ProductsStocks
                        .FirstAsync(x => x.Id == product.ProductStockId);
                    editProductStock.AvailableOrder += product.Quantity;

       
                    await context.SaveChangesAsync();

     
                    ordersUserData.productSockId.RemoveAt(deleteIndex);
                    ordersUserData.orderId.RemoveAt(deleteIndex);
                    ordersUserData.quntity.RemoveAt(deleteIndex);

                    catalogSizes.RemoveAll(x => x.productsStocksId == product.ProductStockId);

                    isDoubleChallenge = true;
                    dataGridCatalog.ItemsSource = null;
                    isDoubleChallenge = false;
                    dataGridCatalog.ItemsSource = catalogSizes;

                    MessageBox.Show("Продукт удалён", "Успех",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void BackUsers_Click(object sender, RoutedEventArgs e)
        {
            dataGridMain.Visibility = Visibility.Visible;
            dataGridCatalog.Visibility = Visibility.Collapsed;
            dataGridMain.ItemsSource = ordersUsersData;
            isSeeOrdersUser = false;
        }

        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {
            Navigate.mainFrame.Navigate(new SelecteUser());
        }

        private void deleteOrder_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;

            if (isEditDate)
            {
                MessageBox.Show("Выключите кнопку изменения даты");
                return;
            }


            if (isDeleteOrder)
            {
                btn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DDDDDD"));
                isDeleteOrder = false;
            }
            else
            {
                btn.Background = new SolidColorBrush(Colors.Green);
                isDeleteOrder = true;
            }



        }

        private void PanelAdminStart_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;

            if (isDeleteOrder)
            {
                MessageBox.Show("Выключите кнопку изменения удаления");
                return;
            }

            if (isEditDate)
            {
                btn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DDDDDD"));
                isEditDate = false;
                panelAdminEnd.Visibility = Visibility.Collapsed;
            }
            else
            {
                btn.Background = new SolidColorBrush(Colors.Green);
                isEditDate = true;

            }
        }

        private async void PutNewDate_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Изменить дату заказ?", "Подтверждение изменения", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                if (DateOnly.TryParse(textDateNew.Text, out DateOnly newDate))
                {
                    var editDate = await context.Orders.Where(x => x.OrderBasket == ordersUserData.orderBasket).ToListAsync();

                    for (int i = 0; i < editDate.Count; i++)
                    {
                        editDate[i].OrderDate = newDate;
                    }

                    await context.SaveChangesAsync();

                    var editDateGrid = ordersUsersData.FindIndex(x => x.orderBasket == editDate.First().OrderBasket);
                    ordersUsersData[editDateGrid].orderDate = newDate.ToString("yyyy-MM-dd");

                    isDoubleChallenge = true;
                    dataGridMain.ItemsSource = null;
                    isDoubleChallenge = false;
                    dataGridMain.ItemsSource = ordersUsersData;
                }
                else
                {
                    MessageBox.Show("Введите коректную дату");
                }
            }
        }
    }
}
