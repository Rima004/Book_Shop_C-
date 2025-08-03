using Guna.UI2.AnimatorNS;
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
    public partial class Edit_loans : Form
    {
        int id_loan;
        public Edit_loans(int id,int id_reader,int id_book,DateTime date,string status)

        {
            InitializeComponent();
            id_loan = id;
            DataTable table_reader = new DataTable();
            dateTimePicker1.Value = date;
            bool flag = DBConection.ConectionDB();
            if (flag)
            {
                DBConection.myCommand.CommandType = CommandType.Text;
                DBConection.myCommand.CommandText = "SELECT LastName+' '+FirstName+' '+Patronymic AS FullName,ReaderID FROM Readers ";
                DBConection.myadapter.SelectCommand = DBConection.myCommand;
                DBConection.myadapter.Fill(table_reader);
                Reader_combo.DataSource = table_reader;
                Reader_combo.DisplayMember = "FullName";
                Reader_combo.ValueMember = "ReaderID";
                Reader_combo.SelectedValue = id_reader;

            }
            full_reader_combo(id_book);
           status_combo.Items.Add(status);

            if(status == "Borrowed")
            {
                status_combo.Items.Add("Returned");
            }
            else
            {
                status_combo.Items.Add("Borrowed");
            }
            status_combo.SelectedIndex = 0;
        }
        private void full_reader_combo(int id)
        {
            DataTable table_book = new DataTable();

            if (DBConection.ConectionDB())
            {
                DBConection.myCommand.CommandType = CommandType.Text;
                DBConection.myCommand.CommandText = "SELECT Title,BookID FROM Books  ";
                DBConection.myadapter.SelectCommand = DBConection.myCommand;
                DBConection.myadapter.Fill(table_book);
                book_combo.DataSource = table_book;
                book_combo.DisplayMember = "Title";
                book_combo.ValueMember = "BookID";

                    book_combo.SelectedValue = id;
            }
            DBConection.CloseDb();

        }

        private bool check()
        {
            int id_reader = Convert.ToInt32(Reader_combo.SelectedValue);
            int id_book = Convert.ToInt32(book_combo.SelectedValue);

            for (int i = 0; i < Books_Loans.table_loans.Tables[0].Rows.Count; i++)
            {
                int current_id = Convert.ToInt32(Books_Loans.table_loans.Tables[0].Rows[i][0]);
                int current_reader = Convert.ToInt32(Books_Loans.table_loans.Tables[0].Rows[i][2]);
                int current_book = Convert.ToInt32(Books_Loans.table_loans.Tables[0].Rows[i][3]);

                if (current_id == id_loan)
                    continue;

                
                if (current_reader == id_reader && current_book == id_book)
                    return false;
            }

            return true; 
        }


        private void delete_button_Click(object sender, EventArgs e)
        {
           DialogResult result =  MessageBox.Show("Вы уверен, что хотите удалить запись?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes) {

                Books_Loans.delete_loan(id_loan);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }

        }

        private void edit_Click(object sender, EventArgs e)
        {
            if (check())
            {
                if (dateTimePicker1.Value <= DateTime.Now)
                {
                    int id_reader = Convert.ToInt32(Reader_combo.SelectedValue);
                    int id_book = Convert.ToInt32(book_combo.SelectedValue);
                    DateTime date = dateTimePicker1.Value.Date;

                    string selectedStatus = status_combo.SelectedItem.ToString(); 
                    bool status = selectedStatus == "Returned";                  

                    Books_Loans.edit_loan(id_loan, id_reader, id_book, date, status);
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
                MessageBox.Show("Такая запись уже есть");
            }
        }
        }
}
