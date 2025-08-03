using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;


namespace bd_1
{
    internal class Laast_table
    {

        public static DataSet table_author_book = new DataSet();



        static public void get_table()
        {
            try
            {
                table_author_book = new DataSet();

                if (DBConection.ConectionDB())
                {
                    DBConection.myCommand.CommandText = "SELECT * FROM View_BookAuthors;";
                    DBConection.myadapter.SelectCommand = DBConection.myCommand;
                    DBConection.myadapter.Fill(table_author_book);

                    
                    table_author_book.Tables[0].Columns[3].ColumnName = "First Name";
                    table_author_book.Tables[0].Columns[4].ColumnName = "Last Name";
                    DBConection.CloseDb();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при подключении:" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        public static void Add(int id_book,int id_author)
        {
            if (DBConection.ConectionDB())
            {

                try
                {

                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.CommandText = "AddBookAuthor";
                    DBConection.myCommand.Parameters.AddWithValue("@BookID", id_book);
                    DBConection.myCommand.Parameters.AddWithValue("@AuthorID", id_author);
                    DBConection.myCommand.ExecuteNonQuery();
                    MessageBox.Show("Запись успешно добавлена");

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Произошла ошибка при поппыткедоьавить запись: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }
            else
            {
                MessageBox.Show("Ошибка при подключении:", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }


        public static void delete(int id_book,int id_author)
        {
            if (DBConection.ConectionDB())
            {

                try
                {

                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.CommandText = "DeleteBookAuthor";
                    DBConection.myCommand.Parameters.AddWithValue("@BookID", id_book);
                    DBConection.myCommand.Parameters.AddWithValue("@AuthorID", id_author);
                    DBConection.myCommand.ExecuteNonQuery();
                    MessageBox.Show("Запись успешно удалена");

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Произошла ошибка при поппыткедоьавить запись: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }
            else
            {
                MessageBox.Show("Ошибка при подключении:", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }


        public static void update(int id_book, int id_author_Old,int id_new_author)
        {
            if (DBConection.ConectionDB())
            {

                try
                {

                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.CommandText = "UpdateBookAuthor";
                    DBConection.myCommand.Parameters.AddWithValue("@BookID", id_book);
                    DBConection.myCommand.Parameters.AddWithValue("@OldAuthorID", id_author_Old);
                    DBConection.myCommand.Parameters.AddWithValue("@NewAuthorID", id_new_author);
                    DBConection.myCommand.ExecuteNonQuery();
                    MessageBox.Show("Запись успешно редактирована");

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Произошла ошибка при поппыткедоьавить запись: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }
            else
            {
                MessageBox.Show("Ошибка при подключении:", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }


    }
}
