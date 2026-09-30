using MiracleShoe.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiracleShoe
{
    public class AddOrderUser
    {
        private static AddOrderUser _instance = null!;
        public static AddOrderUser Instance
        {
            get
            {
                if (_instance != null)
                {
                    return _instance;
                }
                else
                {
                    _instance = new AddOrderUser();
                    return _instance;
                }
            }
        }

        private UserData? _user;

        private AddOrderUser()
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
