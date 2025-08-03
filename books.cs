using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace bd_1
{
    internal class books 
    {
       static public DataSet table_books = new DataSet();


        static public void Get_books()
        {
            table_books = new DataSet();
            try
            {
                DBConection.ConectionDB();
                DBConection.myCommand.CommandType = CommandType.Text;
                DBConection.myCommand.CommandText = "SELECT * FROM ViewBooks";
                DBConection.myadapter.SelectCommand = DBConection.myCommand;
                DBConection.myadapter.Fill(table_books);


                table_books.Tables[0].Columns[0].ColumnName = "Id";
                table_books.Tables[0].Columns[1].ColumnName = "Title";
                table_books.Tables[0].Columns[2].ColumnName ="Publisher";
                table_books.Tables[0].Columns[3].ColumnName = "Year";
                table_books.Tables[0].Columns[4].ColumnName = "Price";
                table_books.Tables[0].Columns[5].ColumnName = "Genre";
             
                DBConection.CloseDb();



            }
            catch
            {
                MessageBox.Show("Ошибка");

            }

        }

        static public void  Add_alement(string title, int Publisher_id, int year, decimal price, int genre_id, string image_path)
        {
            try
            {
            
                    DBConection.ConectionDB();
                    DBConection.myCommand.CommandText = "AddBook";
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;

                    DBConection.myCommand.Parameters.Clear();


                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 255)).Value = title;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@PublisherID", SqlDbType.Int)).Value = Publisher_id;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@PublicationYear", SqlDbType.Int)).Value = year;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Price", SqlDbType.Decimal)).Value = price;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@GenreID", SqlDbType.Int)).Value = genre_id;
                if (image_path != "")
                {
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Image", SqlDbType.NVarChar, 255)).Value = image_path;
                }
                else
                {
                    string targetPath = @"E:\С#\bd_1\Images\" + "default.jpeg";
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Image", SqlDbType.NVarChar, 255)).Value = targetPath;
                }



                    DBConection.myCommand.ExecuteNonQuery();

                    MessageBox.Show("Книга успешно добавлена!");
                DBConection.CloseDb();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Возникла ошибка при добавлении: " + ex.Message);
            }

        }

         public static int search_book(string title, string author)
        {
            int id = 0;

            try
            {
                DBConection.myCommand.CommandText = "SELECT BookID FROM Books WHERE Title = @Title AND Author = @Author";
                DBConection.myCommand.CommandType = CommandType.Text;
                DBConection.myCommand.Parameters.Clear();

                DBConection.myCommand.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 150)).Value = title;
                DBConection.myCommand.Parameters.Add(new SqlParameter("@Author", SqlDbType.NVarChar, 100)).Value = author;

                SqlDataReader reader = DBConection.myCommand.ExecuteReader();

                if (reader.Read())
                {
                    id = reader.GetInt32(0);
                }

                reader.Close();
                DBConection.CloseDb();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка");
            }

            return id;
        }

        public static void update_book(int book_ID,string title, int publisher_id, int year, decimal price, int genre_id, string puth_image)
        {
            if (DBConection.ConectionDB())
            {

                try
                {
                  
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.CommandText = "UpdateBookByID";
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@BookID", SqlDbType.Int)).Value = book_ID;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 255)).Value = title;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@PublisherID", SqlDbType.Int)).Value = publisher_id;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@PublicationYear", SqlDbType.Int)).Value = year;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Price", SqlDbType.Decimal)).Value = price;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@GenreID", SqlDbType.Int)).Value = genre_id;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Image", SqlDbType.NChar,255)).Value = puth_image;
                 
                    DBConection.myCommand.ExecuteNonQuery();
                    DBConection.CloseDb();
                    MessageBox.Show("Книга успешно редактирована!");


                }
              catch (Exception ex)
            {
                    MessageBox.Show("Возникла ошибка при редактирование: " + ex.Message);
                }

            }
            



        }

        public static void delete_book(int book_ID)
        {
            if (DBConection.ConectionDB())
            {

                try
                {
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.CommandText = "DeleteBook";
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@BookID", SqlDbType.Int)).Value = book_ID;
                    DBConection.myCommand.ExecuteNonQuery();
                    DBConection.CloseDb();
                    MessageBox.Show("Книга успешно удалена!");

                }
                catch
                {
                    MessageBox.Show("Возникла ошибка при удалении: ");
                }

            }
        }


        public static DataTable chart()
        {
                DataTable chart = new DataTable();
            if (DBConection.ConectionDB())
            {
                DBConection.myCommand.CommandType = CommandType.Text;
                DBConection.myCommand.CommandText = "SELECT * FROM View_BookCountByGenre";
                SqlDataAdapter new_adapter = new SqlDataAdapter(DBConection.myCommand);
                new_adapter.Fill(chart);

                DBConection.CloseDb();

            }
            else
            {
                MessageBox.Show("Ошибка при подклбчение", "Ошибка");
                return null;
            }


            return chart;


        }


        public static DataTable chart2()
        {
            DataTable chart = new DataTable();
            if (DBConection.ConectionDB())
            {
                DBConection.myCommand.CommandType = CommandType.Text;
                DBConection.myCommand.CommandText = "SELECT * FROM View_Books_By_Year";
                SqlDataAdapter new_adapter = new SqlDataAdapter(DBConection.myCommand);
                new_adapter.Fill(chart);

                DBConection.CloseDb();

            }
            else
            {
                MessageBox.Show("Ошибка при подклбчение", "Ошибка");
                return null;
            }


            return chart;


        }

        public static decimal min_price()
        {
            if (DBConection.ConectionDB())
            {
                DBConection.myCommand.CommandType = CommandType.Text;
                DBConection.myCommand.CommandText = "SELECT MIN(Price) AS MinPrice\r\nFROM Books";
                
                object min = DBConection.myCommand.ExecuteScalar();
                DBConection.CloseDb();
                return Convert.ToDecimal(min);

            }
            else
            {
                MessageBox.Show("Ошибка при подключении");
                return 0;
            }
        }

        public static decimal max_price()
        {
            if (DBConection.ConectionDB())
            {
                DBConection.myCommand.CommandType = CommandType.Text;
                DBConection.myCommand.CommandText = "SELECT MAX(Price) AS MinPrice\r\nFROM Books";

                object min = DBConection.myCommand.ExecuteScalar();
                DBConection.CloseDb();
                return Convert.ToDecimal(min);

            }
            else
            {
                MessageBox.Show("Ошибка при подключении");
                return 0;
            }
        }

    }
}
