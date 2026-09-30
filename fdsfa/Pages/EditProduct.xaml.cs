using MiracleShoe.Models;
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

namespace MiracleShoe.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditProduct.xaml
    /// </summary>
    public partial class EditProduct : Page
    {
        public int productId { get; set; }
        public int productsStocksId { get; set; }
        public string? imageSource { get; set; }
        public string nameProduct { get; set; } = null!;
        public string description { get; set; } = null!;
        public string? categoriy { get; set; } = null!;
        public string? manufactire { get; set; } = null!;
        public string structure { get; set; } = null!;
        public double size { get; set; }
        public int quantity { get; set; }
        public double price { get; set; }
        public EditProduct(DataGridCatalogSize dataGridCatalog)
        {
            InitializeComponent();

            productId = dataGridCatalog.productId;
            productsStocksId = dataGridCatalog.productsStocksId;
            imageSource = dataGridCatalog.imageSource;
            nameProduct = dataGridCatalog.nameProduct;
            description = dataGridCatalog.description;
            categoriy   = dataGridCatalog.categoriy;
            manufactire = dataGridCatalog.manufactire;
            structure = dataGridCatalog.structure;
            size = dataGridCatalog.size;
            quantity = dataGridCatalog.quantity;
            price = dataGridCatalog.price;


        }

        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {

        }

        private void productsSize_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void quntitySelecte_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void BackPage_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
