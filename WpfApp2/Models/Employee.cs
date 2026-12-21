using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp2.Models
{
    internal class Employee : Account
    {
        public Employee(string login, string password) : base(login, password)
        {
        }
    }
}
