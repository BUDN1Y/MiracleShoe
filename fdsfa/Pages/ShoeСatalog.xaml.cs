using Azure.Core;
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
        UserData? user;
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
        public event PropertyChangedEventHandler? PropertyChanged;
        public ShoeСatalog()
        {
            InitializeComponent();
            DataContext = this;
            Navigate.mainCatalogFrame = mainCatalogFrame;
            UpdateUser();
            Navigate.mainCatalogFrame.Navigate(new Catalog());
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void UpdateUser()
        {
            user = User.Instance.GetUserData();
          
            if (user == null)
            {
                userNameTB.Visibility = Visibility.Collapsed;
                userRoleTB.Visibility = Visibility.Collapsed;
                userName = "Гость";
                User.Instance.isGuest = true;
            }
            else
            {
                userName = $"{user.surname} {user.name} {user.patronymic}";
                userRole = user.roleName;
                User.Instance.isGuest = false;
            }
        }

    }
}
