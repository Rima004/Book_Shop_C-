using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bd_1
{
    internal class Books_Loans
    {

        public static DataSet table_loans = new DataSet();


        public static void get_data()
        {

            table_loans = new DataSet();
            try
            {
                DBConection.ConectionDB();
                DBConection.myCommand.CommandType = CommandType.Text;
                DBConection.myCommand.CommandText = "SELECT * FROM View_OrderItems_Details_En";
                DBConection.myadapter.SelectCommand = DBConection.myCommand;
                DBConection.myadapter.Fill(table_loans);


                table_loans.Tables[0].Columns[0].ColumnName = "Id";
                table_loans.Tables[0].Columns[1].ColumnName = "Reader full name";
                table_loans.Tables[0].Columns[2].ColumnName = "Reader_id";
                table_loans.Tables[0].Columns[3].ColumnName = "Book_id";
                table_loans.Tables[0].Columns[4].ColumnName = "Title";
                table_loans.Tables[0].Columns[5].ColumnName = "Date";
                table_loans.Tables[0].Columns[6].ColumnName = "Status";
                DBConection.CloseDb();



            }
            catch
            {
                MessageBox.Show("Ошибка");

            }


        }


        public static void add(int reader_id,int id_book,DateTime date_loan,bool status = false)
        {

            if (DBConection.ConectionDB())
            {
                try
                {
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandText = "AddOrderItem";
                    DBConection.myCommand.Parameters.AddWithValue("@ReaderID", reader_id);
                    DBConection.myCommand.Parameters.AddWithValue("@BookID", id_book);
                    DBConection.myCommand.Parameters.AddWithValue("@OrderDate ", date_loan);
                    DBConection.myCommand.Parameters.AddWithValue("@ReturnStatus", status);
                    DBConection.myCommand.ExecuteNonQuery();

                    MessageBox.Show("Успех!");

                    DBConection.CloseDb();




                }
                catch
                {
                    MessageBox.Show("Произошла ошибка при добавлении новой записи","Ошибка",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }

            }
            else
            {
                MessageBox.Show("Ошибка при подклбчении");
            }
        }


        public static void delete_loan(int id)
        {
            if (DBConection.ConectionDB())
            {
                try
                {
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandText = "DeleteOrderItem";
                    DBConection.myCommand.Parameters.AddWithValue("@OrderItemID",id);
                  
                    DBConection.myCommand.ExecuteNonQuery();

                    MessageBox.Show("Запись успешна удалена!");

                    DBConection.CloseDb();




                }
                catch
                {
                    MessageBox.Show("Произошла ошибка при добавлении новой записи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else
            {
                MessageBox.Show("Ошибка при подклбчении");
            }
        }


        public static void edit_loan(int id,int id_reader,int id_book,DateTime date,bool status)
        {

            if (DBConection.ConectionDB())
            {
                try
                {
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandText = "UpdateOrderItem";
                    DBConection.myCommand.Parameters.AddWithValue("@OrderItemID", id);

                    DBConection.myCommand.Parameters.AddWithValue("@ReaderID", id_reader);
                    DBConection.myCommand.Parameters.AddWithValue("@BookID", id_book);
                    DBConection.myCommand.Parameters.AddWithValue("@OrderDate ", date);
                    DBConection.myCommand.Parameters.AddWithValue("@ReturnStatus", status);
                    DBConection.myCommand.ExecuteNonQuery();

                    MessageBox.Show("Запись усрешно реадктирована!");

                    DBConection.CloseDb();




                }
                catch
                {
                    MessageBox.Show("Произошла ошибка при добавлении новой записи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else
            {
                MessageBox.Show("Ошибка при подклбчении");
            }
        }


        public static DataTable chart()
        {


            DataTable dt = new DataTable();
            if (DBConection.ConectionDB())
            {
                try
                {
                    DBConection.myCommand.CommandType = CommandType.Text;
                  
                    DBConection.myCommand.CommandText = "SELECT * FROM View_ReturnStatusStats";
                    DBConection.myadapter.SelectCommand = DBConection.myCommand;
                    DBConection.myadapter.Fill(dt);
 
                    DBConection.CloseDb();

                }
                catch
                {
                    MessageBox.Show("Произошла ошибка при добавлении новой записи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else
            {
                MessageBox.Show("Ошибка при подклбчении");
            }

            return dt;
        }


    }
}
