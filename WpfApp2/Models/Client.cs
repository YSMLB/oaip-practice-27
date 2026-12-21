using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp2.Models
{
    internal class Client : Account
    {

        public Client( string login, string password) : base (login, password) { }
    }
}
