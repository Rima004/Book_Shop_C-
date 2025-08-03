using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bd_1
{
    public partial class Help : Form
    {
        public Help()
        {
            InitializeComponent();
            richTextBox1.Text = "Library Database Overview\r\n\r\n" +
  "This database manages information about books, authors, genres, publishers, readers, and book loans. It includes the following key tables:\r\n\r\n" +
  "Authors: Contains author details such as ID, first name, last name, and initials.\r\n\r\n" +
  "Genres: Lists various book genres.\r\n\r\n" +
  "Publishers: Stores publisher information including name, city, and phone number.\r\n\r\n" +
  "Books: Contains book details like title, publisher, publication year, price, genre, and an image.\r\n\r\n" +
  "BookAuthors: A many-to-many relationship table linking books and authors.\r\n\r\n" +
  "Readers: Stores information about library readers, including personal and contact details.\r\n\r\n" +
  "OrderItems: Tracks book loans, linking readers to the books they borrowed, along with loan date and return status.\r\n\r\n" +
  "The database also includes views for easy querying, such as listing books with their authors and publishers, counting books by publisher or author, and calculating average book prices by genre.\r\n\r\n" +
  "Stored procedures and functions support adding, updating, and deleting authors, ensuring data integrity and ease of management.\r\n\r\n" +
  "This setup provides a comprehensive system to manage library resources efficiently.";

        }


    }
}
