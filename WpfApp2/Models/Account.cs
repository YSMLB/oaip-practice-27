using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Documents;

namespace WpfApp2.Models
{
    internal class Account
    {
        public string Login { get; set; }
        public string Password { get; set; }

        public Account(string login, string password)
        {
            Login = login;
            Password = password;
        }

        public bool Auth(string login, string password)
        {

            if (login == Login && password == Password)
            {
                return true;
            }
            else 
            {
                return false;
            }
        }
    }
}
