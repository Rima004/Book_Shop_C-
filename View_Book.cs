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
    public partial class View_Book : Form
    {
        public View_Book( string title,string publisher,string year,string price,string genre, string image)
        {
          
            InitializeComponent();
            title_tx.Text = title;
            publisher_txt.Text = publisher;
            year_txt.Text = year;
            image_book.ImageLocation = image;
            image_book.SizeMode = PictureBoxSizeMode.Zoom;
            price_txt.Text = price;
            genre_txt.Text = genre;
        }

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
