using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Management_System
{
    public abstract class Person
    { 
         public int ID { get; set; }
         public string Name { get; set; }
         public string Email { get; set; }

        public Person(int id , string name , string email)
        {
            ID = id;
            Name = name;
            Email = email;

        }    
          public virtual string GetDetails()
        {

            return $"ID : {ID},Name: {Name}";
        
        }
      
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new AddBookForm());
        }
    }
}
