using MiracleShoe.Models; //!
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiracleShoe
{
    public class User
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
