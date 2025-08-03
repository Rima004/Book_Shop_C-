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
    public partial class Edit_Last : Form
    {
        int book;
        int author;
        public Edit_Last(int id_book,int id_author)
        {
            InitializeComponent();
            book = id_book;
            author = id_author;
            full_author_combo();
            full_book_combo();
            Author_combo.SelectedValue = author;
            Book_combo.SelectedValue=book;
        }
        private void full_author_combo()
        {
            DataTable author_book = new DataTable();

            if (DBConection.ConectionDB())
            {
                DBConection.myCommand.CommandType = CommandType.Text;
                DBConection.myCommand.CommandText = @"
            SELECT 
                ISNULL(FirstName, '') + ' ' + ISNULL(LastName, '') + ' ' + ISNULL(Initials, '') AS Name, 
                AuthorID 
            FROM Authors";

                DBConection.myadapter.SelectCommand = DBConection.myCommand;
                DBConection.myadapter.Fill(author_book);

                Author_combo.DataSource = author_book;
                Author_combo.DisplayMember = "Name";
                Author_combo.ValueMember = "AuthorID";
            }

            DBConection.CloseDb();
        }

        private void full_book_combo()
        {
            DataTable table_book = new DataTable();

            if (DBConection.ConectionDB())
            {
                DBConection.myCommand.CommandType = CommandType.Text;
                DBConection.myCommand.CommandText = "SELECT Title,BookID FROM Books  ";
                DBConection.myadapter.SelectCommand = DBConection.myCommand;
                DBConection.myadapter.Fill(table_book);
                Book_combo.DataSource = table_book;
                Book_combo.DisplayMember = "Title";
                Book_combo.ValueMember = "BookID";


            }
            DBConection.CloseDb();

        }

      
        private void delete_button_Click(object sender, EventArgs e)
        {
            Laast_table.delete(book, author);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void edit_Click(object sender, EventArgs e)
        {
            int book_id = Convert.ToInt32(Book_combo.SelectedValue);
            int New_author_id = Convert.ToInt32(Author_combo.SelectedValue);
            int old_id_author = author;

            Laast_table.update(book_id, old_id_author, New_author_id);
            this.DialogResult = DialogResult.OK;
            this.Close();

        }
    }
}
