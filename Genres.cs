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
    internal class Genres
    {

        public static DataSet genres = new DataSet();



        static public void get_Genres()
        {
            try
            {
                genres = new DataSet();
              
                if (DBConection.ConectionDB())
                {
                    DBConection.myCommand.CommandText = "SELECT * FROM ViewGenres_Name";
                    DBConection.myadapter.SelectCommand = DBConection.myCommand;
                    DBConection.myadapter.Fill(genres);

                    genres.Tables[0].Columns[0].ColumnName = "Name Genre";

                    DBConection.CloseDb();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при подключении:" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void Add_genre(string name_genre)
        {
            try
            {

                if (DBConection.ConectionDB())
                {
                    DBConection.myCommand.CommandText = "AddGenre";
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar, 100)).Value = name_genre;
                    DBConection.myCommand.ExecuteNonQuery();
                    MessageBox.Show("Жанр успешно добавлен!");
                    DBConection.CloseDb();

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Ошибка при добавлении:" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        public static DataTable delete_genre_views()
        {
            try
            {  DataTable view_genres = new DataTable();

                DBConection.myCommand.CommandText = "SELECT * FROM ViewGenres";
                DBConection.myadapter.SelectCommand = DBConection.myCommand;
                DBConection.myadapter.Fill(view_genres);
                DBConection.CloseDb();
                return view_genres;


            }
            catch(Exception ex)
            {
                MessageBox.Show("Ошибка :" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }


        public static void delete_genre(int n)
        {
            try
            {

                if(DBConection.ConectionDB())
                {
                    DBConection.myCommand.CommandText = "DeleteGenre";
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@GenreID", SqlDbType.Int)).Value = n;
                    DBConection.myCommand.ExecuteNonQuery();
                    MessageBox.Show("Жанр успешно удален!");



                    DBConection.CloseDb();
                }

            }
            catch(Exception ex)
            {
                MessageBox.Show("Ошибка при удалении:" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




       public static void edit_genre(int n, string update_genre)
        {


            try
            {
                if (DBConection.ConectionDB())
                {

                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.CommandText = "EditGenre";
                    DBConection.myCommand.Parameters.Clear();

                    DBConection.myCommand.Parameters.Add(new SqlParameter ("@GenreID", SqlDbType.Int)).Value = n;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@NewName", SqlDbType.NVarChar,100)).Value = update_genre;
                    DBConection.myCommand.ExecuteNonQuery();

                    MessageBox.Show("Жанр успешно редактирован!");
                    DBConection.CloseDb();


                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при редактирование:" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }   
    
    
    
    
    
    
    
    }


  
}
