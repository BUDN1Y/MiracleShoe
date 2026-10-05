using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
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
using Microsoft.EntityFrameworkCore;
using MiracleShoe.Models;
using MiracleShoe.ModelsDB; //важно

namespace MiracleShoe.Pages
{
    /// <summary>
    /// Логика взаимодействия для Authorization.xaml
    /// </summary>
    public partial class Authorization : Page
    {
        MiracleShoeDbContext context = new MiracleShoeDbContext();
        public Authorization()
        {
            InitializeComponent();
            User.Instance.currentHeadingPage = "Авторизация";
        }

        private async void Entry_Click(object sender, RoutedEventArgs e)
        {
            string login = log.Text;

            var user = await context.Users
               .Where(x => x.Login == login)
               .Select(x => new UserData
               {
                   id = x.Id,
                   surname = x.Surname,
                   name = x.Name,
                   patronymic = x.Patronymic,
                   roleId = x.RoleId,
                   roleName = x.Role.Role1
               }).FirstOrDefaultAsync();


            if (user != null)
            {
                User.Instance.SetUserData(user);
                Navigate.mainFrame.Navigate(new ShoeСatalog());
            }
            else
            {
                User.Instance.DeleteUser();
                Navigate.mainFrame.Navigate(new ShoeСatalog());
            }
        }
    }
}
