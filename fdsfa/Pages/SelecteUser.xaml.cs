using Azure.Identity;
using Microsoft.EntityFrameworkCore;
using MiracleShoe.Models;
using MiracleShoe.ModelsDB;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Логика взаимодействия для SelecteUser.xaml
    /// </summary>
    public partial class SelecteUser : Page
    {
        MiracleShoeDbContext context = new MiracleShoeDbContext();

        public SelecteUser()
        {
            InitializeComponent();
            User.Instance.currentHeadingPage = "Выбор пользователя";
            DataContext = this;      
            GetUsers();
        }

        private async void GetUsers()
        {
            var users = await context.Users.Select(x => new UserData
            {
                id = x.Id,
                name = x.Name,
                surname = x.Surname,
                patronymic = x.Patronymic,
                roleName = x.Role.Role1,
            }).ToListAsync();

            dataGridMain.ItemsSource = users.OrderBy(x => x.roleName);
        }

        private void dataGridMain_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DataGrid dataGrid = (DataGrid)sender;
            var selectedItem = (UserData)dataGrid.CurrentItem;

            AddOrderUser.Instance.SetUserData(selectedItem);

            Navigate.mainFrame.Navigate(new ShoeСatalog());
        }
    }
}
