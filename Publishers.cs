using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace bd_1
{
    internal class Publishers
    {
        public static DataSet publisher = new DataSet();


        static public void Get_publishers()
        {
            publisher = new DataSet();
            try
            {
                DBConection.ConectionDB();
                DBConection.myCommand.CommandType = CommandType.Text;
                DBConection.myCommand.CommandText = "SELECT * FROM View_table_Publishers";
                DBConection.myadapter.SelectCommand = DBConection.myCommand;
                DBConection.myadapter.Fill(publisher);



                publisher.Tables[0].Columns[0].ColumnName = "Name Publisher";
                publisher.Tables[0].Columns[1].ColumnName = "City";
                publisher.Tables[0].Columns[2].ColumnName = "Phone";
                DBConection.CloseDb();



            }
            catch
            {
                MessageBox.Show("Ошибка");

            }

        }

        public static DataTable delete_genre_views()
        {
            try
            {
                DataTable view_publisheres = new DataTable();

                DBConection.myCommand.CommandText = "SELECT * FROM ViewPublishers";
                DBConection.myadapter.SelectCommand = DBConection.myCommand;
                DBConection.myadapter.Fill(view_publisheres);
                DBConection.CloseDb();
                return view_publisheres;


            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка :" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static void Add_publisher(string name_publicher, string phone,string city)
        {
            try
            {

                if (DBConection.ConectionDB())
                {
                    DBConection.myCommand.CommandText = "AddPublisher";
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar, 100)).Value = name_publicher;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@City", SqlDbType.NVarChar, 50)).Value = city;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Phone", SqlDbType.NVarChar, 20)).Value = phone;
                    DBConection.myCommand.ExecuteNonQuery();
                    MessageBox.Show("Издательство успешно добавлен!");
                    DBConection.CloseDb();

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Ошибка при добавлении:" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static int get_id(string phone)
        {
            int id = 0;

            try
            {
                if (DBConection.ConectionDB())
                {

                    DBConection.myCommand.CommandType = CommandType.Text;
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandText = "SELECT PublisherID FROM Publishers WHERE Phone = @Phone ";
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Phone", SqlDbType.NVarChar)).Value = phone;
                    SqlDataReader read = DBConection.myCommand.ExecuteReader();
                    if (read.HasRows)
                    {
                        read.Read();

                        id = read.GetInt32(0);
                    }
                    read.Close();

                }
                else
                {
                    MessageBox.Show("Ошибка при подклбчении");
                }

            }
            catch{
                MessageBox.Show("Ошибка при поиске");
            }

            return id;
        }


        public static void delete_publisher(int id)
        {
            if(DBConection.ConectionDB())
            {

                try
                {

                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandText = "DeletePublisher";
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@PublisherID", SqlDbType.Int)).Value = id;
                    DBConection.myCommand.ExecuteNonQuery();
                    MessageBox.Show("Удаление издательства прошло успешно");
                    DBConection.ConectionDB();

                }
                catch(Exception ex)
                {
                    MessageBox.Show("Ошибка при удаление: "+ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        
                }


            }
            else
            {
                MessageBox.Show("Ошибка при подклбчении");
            }
        }


        public static void update_publisher(int id,string name_p,string city,string phone)
        {

            if (DBConection.ConectionDB())
            {

                try
                {
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandText = "UpdatePublisher";
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@PublisherID",SqlDbType.Int)).Value = id;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar,100)).Value = name_p;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@City", SqlDbType.NVarChar,50)).Value = city;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Phone", SqlDbType.NVarChar)).Value = phone;
                    DBConection.myCommand.ExecuteNonQuery();
                    MessageBox.Show("Данные успешно обновлены");


                }
                catch
                {
                    MessageBox.Show("Ошибка при редактирование","Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Error);   
                }
            }
            else
            {
                MessageBox.Show("Ошибка при подклбчении","Ошибка",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }

        }

        public static DataTable chart1()
        {
            DataTable chart = new DataTable();
            if (DBConection.ConectionDB())
            {
                DBConection.myCommand.CommandType = CommandType.Text;
                DBConection.myCommand.CommandText = "SELECT * FROM View_BookCountByPublisher";
               SqlDataAdapter adapter = new SqlDataAdapter(DBConection.myCommand);
                adapter.Fill(chart);
                DBConection.CloseDb();

            }
            else
            {
                MessageBox.Show("Призошла оштбка при подключении", "Ошибка");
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
                DBConection.myCommand.CommandText = "SELECT * FROM View_TopPublishersByPrice";
                SqlDataAdapter adapter = new SqlDataAdapter(DBConection.myCommand);
                adapter.Fill(chart);
                DBConection.CloseDb();

            }
            else
            {
                MessageBox.Show("Призошла оштбка при подключении", "Ошибка");
                return null;
            }

            return chart;
        }


        public static bool check_name(string name_p)
        {
            if (DBConection.ConectionDB())
            {
                try
                {
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandType = CommandType.Text;
                    DBConection.myCommand.CommandText = "SELECT PublisherID FROM Publishers WHERE Name = @NamePublisher";
                    DBConection.myCommand.Parameters.AddWithValue("@NamePublisher", name_p);

                    SqlDataReader result = DBConection.myCommand.ExecuteReader();

                    if (result.HasRows)
                    {
                        DBConection.CloseDb();
                        return false;
                    }

                }
                catch
                {
                    MessageBox.Show("Возникла ошибка при поиске");
                }

            }
                DBConection.CloseDb();
                return true;
           
        }





    }
}
