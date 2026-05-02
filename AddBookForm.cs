using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Library_Management_System
{
    public partial class AddBookForm : Form
        
    {
        Library myLibrary = new Library();
        public AddBookForm()
            
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Book myBook = new Book();
            myBook.BookID = int.Parse(txtID.Text);
            myBook.Title = txtTitle.Text;
            myBook.Author = txtAuthor.Text;
            myBook.Category = BookCategory.Programming;
            string bookData = $"{myBook.BookID}, {myBook.Title} ,{myBook.Author},{myBook.Category}";
            File.AppendAllText("Books.txt", bookData + Environment.NewLine);



            MessageBox.Show("Book Saved Successfully: "+ myBook.Title);
             myLibrary.AddNewBook(myBook);

            txtID.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
