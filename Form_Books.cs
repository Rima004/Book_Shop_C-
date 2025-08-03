using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
namespace bd_1
{
    public partial class Form_Books : Form
    {
        public Form_Books(string role)
        {
            InitializeComponent();
            Full_ComboBox();
          
            books_view.Columns.Clear();

            books.Get_books();

            switch (role)
            {

                case "admin":
                    break;
                case "accountant":
                    button1.Enabled = false;
                    toggle_mode.Hide();
                    label1.Hide();
                    view_book.Enabled = false;
                    break;
                case "librarian":

                    break;
            }

            books_view.DataSource =  books.table_books.Tables[0];
            books_view.Columns["Image"].Visible = false;
            books_view.Columns["Id"].Visible = false;
        }

        private void Form_Books_Load(object sender, EventArgs e)
        {

        }

       private void Full_ComboBox()
        {
           

            decimal min_price = books.min_price();
            decimal max_price = books.max_price();
            decimal step = 50;
            price_filter.Items.Clear();
            for (decimal i = min_price; i <= max_price; i += step) {
                decimal upper = i + step;
                if (upper > max_price) upper = max_price; 
                string interval_price = $"{i:0.00} - {upper:0.00}";
                price_filter.Items.Add(interval_price);
            }
 price_filter.Items.Add("All");
        }



        private void UpdateRowHeaders()
        {
            for (int i = 0; i < books_view.Rows.Count; i++)
            {
                books_view.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }


        private void get_data()
        {
            try
            {
                books_view.DataSource = null;
                books_view.Rows.Clear();
                books_view.Columns.Clear();

                books.Get_books();

                if (books.table_books.Tables.Count > 0)
                {
                    books_view.DataSource = books.table_books.Tables[0];
                    books_view.Columns["Image"].Visible = false;
                    books_view.Columns["Id"].Visible = false;

                }
                else
                {
                    MessageBox.Show("Нет данных для отображения.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }


        private void button1_Click_1(object sender, EventArgs e)
        {
            Form_bookAdd form_BookAdd = new Form_bookAdd();
            if (form_BookAdd.ShowDialog() == DialogResult.OK)
            {
                get_data();
            }
        }

   

      

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

         

            string filterText = guna2TextBox1.Text.Trim().Replace("'", "''");

            string filter = $"Title LIKE '%{filterText}%' OR " +
                            $"Publisher LIKE '%{filterText}%' OR " +
                            $"Genre LIKE '%{filterText}%'";

            (books_view.DataSource as DataTable).DefaultView.RowFilter = filter;

        }

 

        private void button2_Click(object sender, EventArgs e)
        {
            Statistics_Books book = new Statistics_Books();
            book.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Books_Statitcs statics1 = new Books_Statitcs();
            statics1.Show();
        }

        private void toggle_mode_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void books_view_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            if (toggle_mode.Checked == true)
            {
                int id = Convert.ToInt32(books_view.SelectedRows[0].Cells[0].Value);
                string title = books_view.SelectedRows[0].Cells[1].Value.ToString();
                string publisher = books_view.SelectedRows[0].Cells[2].Value.ToString();
                int year = Convert.ToInt32(books_view.SelectedRows[0].Cells[3].Value);
                decimal price = Convert.ToDecimal(books_view.SelectedRows[0].Cells[4].Value);
                string genre = books_view.SelectedRows[0].Cells[5].Value.ToString();
                string image = books_view.SelectedRows[0].Cells[6].Value.ToString();

                Books_edit new_edit = new Books_edit(id,title, publisher, year, price, genre, image);
                DialogResult result = new_edit.ShowDialog();
                if (result == DialogResult.OK)
                {
                    get_data();
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void price_filter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (price_filter.SelectedItem != null)
            {
                if (price_filter.SelectedItem.ToString() == "All")
                {
                    (books_view.DataSource as DataTable).DefaultView.RowFilter = "";
                    return;
                }

                string[] prices = price_filter.SelectedItem.ToString().Split('-');
                decimal min = Convert.ToDecimal(prices[0].Trim());
                decimal max = Convert.ToDecimal(prices[1].Trim());


                string filter = $"Price >= {min.ToString(CultureInfo.InvariantCulture)} AND Price <= {max.ToString(CultureInfo.InvariantCulture)}";

                (books_view.DataSource as DataTable).DefaultView.RowFilter = filter;
            }
        }

        private void books_view_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {

            for (int i = e.RowIndex; i < e.RowIndex + e.RowCount; i++)
            {
                books_view.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }

        private void books_view_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            UpdateRowHeaders();
        }

        private void books_view_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void view_book_Click(object sender, EventArgs e)
        {
            string title = books_view.SelectedRows[0].Cells[1].Value.ToString();
            string publisher = books_view.SelectedRows[0].Cells[2].Value.ToString();
            string year = books_view.SelectedRows[0].Cells[3].Value.ToString();
            string price = books_view.SelectedRows[0].Cells[4].Value.ToString();
            string genre = books_view.SelectedRows[0].Cells[5].Value.ToString();
            string image = books_view.SelectedRows[0].Cells[6].Value.ToString();
            View_Book view_new = new View_Book(title, publisher, year, price, genre, image);
            view_new.Show();


        }
    }
}
