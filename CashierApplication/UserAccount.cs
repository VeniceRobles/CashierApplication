using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashierApplication
{
    internal class UserAccount
    {
        private string full_name;
        protected string user_name;
        protected string user_password;

        public UserAccount(string name, string username, string password)
        {
            this.full_name = name;
            this.user_name = username;
            this.user_password = password;
        }

        public bool validateLogin (string username, string password){
            if (user_name == username && user_password == password)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public string getFullName()
        {
            return full_name;
        }
    }
}
