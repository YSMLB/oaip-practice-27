using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Text;

namespace WpfApp2.Models
{
    internal class Department : Account
    {
        public Department(string login, string password) : base(login, password) { }
    }
}
