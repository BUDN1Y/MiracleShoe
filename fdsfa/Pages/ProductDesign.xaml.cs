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
            User.Instance.currentHeadingPage = "Выбор обуви";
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
          
            for (int i = 0; i < sizes.Count; i++)
            {
                productsSize.Items.Add(sizes[i].size.ToString());
            }
           
        }
        private void ProductsSize_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isResetting) return;

            ComboBox comboBox = (ComboBox)sender;
            selectedItemSize = Convert.ToDouble(comboBox.SelectedItem);

            
            countTwoShoe = sizes.FirstOrDefault(x => x.size == selectedItemSize).availableOrder;

            if (countTwoShoe == 0)
            {
                MessageBox.Show("К сажелению этот размер закончился", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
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
                    MessageBox.Show("К сажелению у нас на складе нет столько товаров", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                else if (clirnySelectedProduct == 0)
                {
                    MessageBox.Show("Нельзя выбрать 0", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                else if (clirnySelectedProduct < 0)
                {
                    MessageBox.Show("Выберите не отрицательное число", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                int productStockId = _selectedProduct.sizes.First(x => x.size == selectedItemSize).productStockId;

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
                    MessageBox.Show("У вас этот товар был в заказах этот товар измениться", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    OrdersUser.Instance.PutOrdersUser(ordersUserData);                   
                }
                else
                {
                    OrdersUser.Instance.SetOrdersUser(ordersUserData);
                }
                MessageBox.Show($"Товар добавлен в заказы!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Введите целое число без точек и запятых!!!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }
    }
}
