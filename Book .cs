using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System { 
     public enum BookCategory
{
    Science,
    Literature,
    Programming,
    History,
    Action,
}
     public class Media
    {
        public string Title { get; set; }
        public string Author { get; set; }


    }
    public class Book : Media

    {   
        public int BookID { get; set; }
      
        public BookCategory Category { get; set; }

    }
}
