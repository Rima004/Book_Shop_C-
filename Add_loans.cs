using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bd_1
{
    public partial class Add_loans : Form
    {
        public Add_loans()
        {
            InitializeComponent();

            bool flag = DBConection.ConectionDB();
            DataTable table_reader = new DataTable();
            guna2TextBox1.Text = "Borrowed";
            guna2TextBox1.ForeColor = System.Drawing.Color.Red;
            guna2TextBox1.ReadOnly = true;


            if (flag)
            {
                DBConection.myCommand.CommandType = CommandType.Text;
                DBConection.myCommand.CommandText = "SELECT LastName+' '+FirstName+' '+Patronymic AS FullName,ReaderID FROM Readers ";
                DBConection.myadapter.SelectCommand = DBConection.myCommand;
                DBConection.myadapter.Fill(table_reader);
                Reader_combo.DataSource = table_reader;
                 Reader_combo.DisplayMember = "FullName";
                Reader_combo.ValueMember = "ReaderID";
                
            }
            full_reader_combo();

        }


        private void full_reader_combo()
        {
           DataTable table_book= new DataTable();

            if (DBConection.ConectionDB())
            {
                DBConection.myCommand.CommandType = CommandType.Text;
                DBConection.myCommand.CommandText = "SELECT Title,BookID FROM Books  ";
                DBConection.myadapter.SelectCommand = DBConection.myCommand;
                DBConection.myadapter.Fill(table_book);
                book_combo.DataSource = table_book;
                book_combo.DisplayMember = "Title";
                book_combo.ValueMember = "BookID";

               
            }
 DBConection.CloseDb();

        }

        private bool check_reader()
        {
            string book_name = book_combo.Text.ToString();
            string full_name_reader = Reader_combo.Text.ToString();

            for (int i = 0; i < Books_Loans.table_loans.Tables[0].Rows.Count; i++) {

                if (Books_Loans.table_loans.Tables[0].Rows[i][1].ToString() == full_name_reader && Books_Loans.table_loans.Tables[0].Rows[i][4].ToString() == book_name) {

                    return false;
                }
             
             
            }

            return true;
        
        }

   
        private void Add_button_Click(object sender, EventArgs e)
        {
            if (check_reader())
            {
                if (dateTimePicker1.Value <=DateTime.Now) {
                    int id_reader = Convert.ToInt32(Reader_combo.SelectedValue);
                    int id_book = Convert.ToInt32(book_combo.SelectedValue);
                    DateTime date_loan = dateTimePicker1.Value.Date;

                    Books_Loans.add(id_reader, id_book, date_loan);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Дата не может быть больше текущей");
                }

            }
            else
            {
                MessageBox.Show("Уже существует такая запись!");
            }
        }

     
    }
}
