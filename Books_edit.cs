using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bd_1
{
    public partial class Books_edit : Form
    {
        int id_book;
        string puth_image;
       
        
        public Books_edit(int id ,string title, string publisher, int year, decimal price, string genre, string image)
        {
            InitializeComponent();
             id_book = id;
            puth_image = image;
            title_txt.Text = title;
            
            geners.DataSource = Genres.delete_genre_views();
            geners.DisplayMember = "GenreName";
            geners.ValueMember = "GenreID";
            int index_gener = geners.FindString(genre);
            geners.SelectedIndex = index_gener;
            price_txt.Text = price.ToString();
            DataTable view_publishers = new DataTable();
            try
            {
                Boolean flag = DBConection.ConectionDB();
                if (flag)
                {
                    DBConection.myCommand.CommandText = "SELECT * FROM ViewPublishers";
                    DBConection.myadapter.SelectCommand = DBConection.myCommand;
                    DBConection.myadapter.Fill(view_publishers);
                    publisher_box.DataSource = view_publishers;
                    publisher_box.DisplayMember = "PublisherName";
                    publisher_box.ValueMember = "PublisherID";
                    int index_publicher = publisher_box.FindString(publisher);
                    publisher_box.SelectedIndex = index_publicher;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка");
            }
            dateTimePicker1.Value = new DateTime(year, 1, 1);

 
        }

        
      

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

     
        private bool IsEmty()
        {
            if(string.IsNullOrEmpty(title_txt.Text) || string.IsNullOrEmpty(price_txt.Text))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private void edit_book_Click(object sender, EventArgs e)
        {
            if (IsEmty())
            {
                int year = dateTimePicker1.Value.Year;
                decimal price = Convert.ToDecimal(price_txt.Text);
                price = Math.Round(price, 2);
                int g_id = Convert.ToInt32(geners.SelectedValue);
                int p_id = Convert.ToInt32(publisher_box.SelectedValue);
                
                books.update_book(id_book,title_txt.Text,p_id,year,price,g_id,puth_image);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Ошибка \n Зполните все поля и не может повторятся имя автора и название книги!","Ошибка" ,MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void delete_book_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("You want to delete ths book", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                books.delete_book(id_book);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void change_image_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if(ofd.ShowDialog() == DialogResult.OK)
            {
                string selectedPath = ofd.FileName;
                string fileName = Path.GetFileName(selectedPath);
                string targetPath = @"E:\С#\bd_1\Images\" + fileName;

                File.Copy(selectedPath, targetPath, overwrite: true);


                puth_image = targetPath;
            }
        }
    }
}
