using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Text;

namespace WpfApp2.Models
{
    internal class User : Account
    {
        
        public User(string login, string password) : base(login, password) 
        {
        }
    }
}
