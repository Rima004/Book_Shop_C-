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
    public partial class Add_last : Form
    {
        public Add_last()
        {
            InitializeComponent();

            full_book_combo();
            full_author_combo();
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


        private void Add_button_Click(object sender, EventArgs e)
        {
            int id_book = Convert.ToInt32( Book_combo.SelectedValue);
            int id_author = Convert.ToInt32(Author_combo.SelectedValue);
            Laast_table.Add(id_book, id_author);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
