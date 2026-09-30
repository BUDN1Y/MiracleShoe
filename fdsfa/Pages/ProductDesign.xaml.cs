using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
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
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MiracleShoe.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductDesign.xaml
    /// </summary>
    public partial class ProductDesign : Page
    {
        DataGridCatalog _selectedProduct;

        public string userName { get; set; }
        public string userRole { get; set; }
        public string? categoriy { get; set; }
        public string structure { get; set; }
        public string countText { get; set; }
        public string countForeground { get; set; }
        public string description { get; set; }
        public string? imageSource { get; set; }
        public string nameProduct { get; set; } = null!;
        public double price { get; set; }

        List<SizesAndCount> sizes;
        int? countTwoShoe = 0;
        double selectedItemSize;
        bool _isResetting = false;
        public ProductDesign(DataGridCatalog selectedProduct)
        {
            InitializeComponent();
            DataContext = this;

            _selectedProduct = selectedProduct;

            categoriy = selectedProduct.categoriy;
            structure = selectedProduct.structure;
            countText = selectedProduct.countText;
            countForeground = selectedProduct.countForeground;
            description = selectedProduct.description;
            imageSource = selectedProduct.imageSource;
            nameProduct = selectedProduct.nameProduct;
            price = selectedProduct.price;
            sizes = selectedProduct.sizes.ToList();

            var userData = User.Instance.GetUserData();
            userName = $"{userData.name} {userData.surname} {userData.patronymic}";
            userRole = userData.roleName;



            for (int i = 0; i < sizes.Count; i++)
            {
                productsSize.Items.Add(sizes[i].size.ToString());
            }
           
        }

        private void BackPage_Click(object sender, RoutedEventArgs e)
        {
            ShoeСatalog.ClearFocus();
            Navigate.mainFrame.GoBack();
        }

        private void productsSize_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isResetting) return;

            ComboBox comboBox = (ComboBox)sender;
            selectedItemSize = Convert.ToDouble(comboBox.SelectedItem);

            
            countTwoShoe = sizes.FirstOrDefault(x => x.size == selectedItemSize).availableOrder;
            //MessageBox.Show($"{countTwoShoe}, {selectedItemSize}");
            if (countTwoShoe == 0)
            {
                MessageBox.Show("К сажелению этот размер закончился");
                _isResetting = true;
                comboBox.SelectedIndex = -1;
                _isResetting = false;
                return;
            }
        }

        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(quntitySelecte.Text, out int clirnySelectedProduct))
            {
                if (clirnySelectedProduct >= countTwoShoe)
                {
                    MessageBox.Show("К сажелению у нас на складе нет столько товаров");
                    return;
                }
                else if (clirnySelectedProduct == 0)
                {
                    MessageBox.Show("Нельзя выбрать 0");
                    return;
                }
                else if (clirnySelectedProduct < 0)
                {
                    MessageBox.Show("Выберите не отрицательное число");
                    return;
                }

                int productStockId = _selectedProduct.sizes.First(x => x.size == selectedItemSize).productStockId;
                MessageBox.Show($"{productStockId}");
                OrdersUserData ordersUserData = new OrdersUserData()
                {
                    productStockId = productStockId,
                    productName = nameProduct,
                    price = price,
                    countOrderProduct = clirnySelectedProduct,
                    size = selectedItemSize,
                    puthImageProduct = imageSource
                };

                var order = OrdersUser.Instance.GetOrdersUser();

                if (order.Any(x => x.productStockId == productStockId && order.Any(x => x.size == selectedItemSize)))
                {
                    MessageBox.Show("У вас этот товар был в заказах этот товар измениться");
                    OrdersUser.Instance.PutOrdersUser(ordersUserData);                   
                }
                else
                {
                    OrdersUser.Instance.SetOrdersUser(ordersUserData);
                }
                MessageBox.Show($"Товар добавлен в заказы!");
            }
            else
            {
                MessageBox.Show("Введите целое число без точек и запятых!!!");
            }

        }
    }
}
