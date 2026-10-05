using MiracleShoe.Models; 
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiracleShoe
{
    public class User : INotifyPropertyChanged
    {
        private static User _instance = null!;
        public static User Instance 
        { 
            get 
            { 
                if (_instance != null) 
                { 
                    return _instance; 
                } 
                else 
                {
                    _instance = new User();
                    return _instance;
                }
            } 
        }

        private UserData? _user;

        public bool isGuest;
        private string _currentHeadingPage;
        public string currentHeadingPage
        {
            get => _currentHeadingPage;
            set { _currentHeadingPage = value; OnPropertyChanged(nameof(currentHeadingPage)); }
        }
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private User()
        {
            _user = new UserData();
        }

        public UserData? GetUserData()
        {
            return _user;
        }

        public void SetUserData(UserData data)
        {
            _user = data;
        }

        public void DeleteUser()
        {
            _user = null;
        }
    }
}
