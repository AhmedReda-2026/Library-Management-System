using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public class Library
    {

        public List<Book> AllBooks = new List<Book>();
        public void AddNewBook (Book b)
        {
            AllBooks.Add(b);
        }

    }
}
