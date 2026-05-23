using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashierApplication
{
    internal class Cashier : UserAccount
    {
        private string department;

        public Cashier(string name, string username, string password, string department) : base(name, username, password)
        {
            this.department = department;
        }

        public bool validateLogin(string username, string password)
        {
            if (user_name == username && user_password == password)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public string getDepartment()
        {
            return department;
        }
    }
}
