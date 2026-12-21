using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp2.Models
{
    internal class Book : Account
    {
        public string Title { get; set; }
        public string Author { get; set; }

        public Book(string title, string author) : base(string.Empty, string.Empty)
        {
            Title = title;
            Author = author;
        }
    }
}
