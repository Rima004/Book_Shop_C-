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

  
    internal class Readers
    {

       static public DataSet readers_set = new DataSet();


        static public void Get_readers()
        {
            readers_set = new DataSet();
            try
            {
                if (DBConection.ConectionDB())
                {
                    DBConection.myCommand.CommandType = CommandType.Text;
                    DBConection.myCommand.CommandText = "SELECT * FROM Readers_View";
                    DBConection.myadapter.SelectCommand = DBConection.myCommand;
                    DBConection.myadapter.Fill(readers_set);

                    readers_set.Tables[0].Columns[0].ColumnName = "Last name";
                    readers_set.Tables[0].Columns[1].ColumnName = "First name";
                    readers_set.Tables[0].Columns[2].ColumnName = "Patronymic";
                    readers_set.Tables[0].Columns[3].ColumnName = "Class";
                    readers_set.Tables[0].Columns[4].ColumnName = "Birth";
                    readers_set.Tables[0].Columns[5].ColumnName = "Street";
                    readers_set.Tables[0].Columns[6].ColumnName = "House";
                    readers_set.Tables[0].Columns[7].ColumnName = "Apartment";
                    readers_set.Tables[0].Columns[8].ColumnName = "Phone";

                }

                DBConection.CloseDb();






            }
            catch (Exception ex)
            {

                MessageBox.Show("Возникла ошибка при подключение:"+ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        public static void add_reader(string LastName, string FirstNam, string Patronymic, string Class, DateTime birthDate, string Street, string House, string Apartment, string Phone)
        {
            if(DBConection.ConectionDB())
            {

                try
                {
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.CommandText = "AddReader";
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@LastName",SqlDbType.NVarChar,50)).Value =LastName;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@FirstName",SqlDbType.NVarChar,50)).Value =FirstNam;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Patronymic",SqlDbType.NVarChar,50)).Value=Patronymic;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Class",SqlDbType.NVarChar,20)).Value =Class;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@BirthDate", SqlDbType.Date)).Value = birthDate;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Street", SqlDbType.NVarChar, 100)).Value = Street;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@House", SqlDbType.NVarChar, 10)).Value = House;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Apartment", SqlDbType.NVarChar, 10)).Value = Apartment;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Phone", SqlDbType.NVarChar, 20)).Value = Phone;
                    DBConection.myCommand.ExecuteNonQuery();
                    DBConection.CloseDb();

                    MessageBox.Show("Новый читатель был успешно добавлен!", "Добавление", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                catch (Exception ex)
                {

                    MessageBox.Show("Возникла ошибка при добавлении: "+ex.Message,"Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }
            else
            {

                MessageBox.Show("Ошибка при подключении","Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }




        public static void delete_reader(int id_reader)
        {
            if(DBConection.ConectionDB())
            {
                try
                {
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.CommandText = "DeleteReader";
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@ReaderID",SqlDbType.Int)).Value = id_reader;
                    DBConection.myCommand.ExecuteNonQuery ();
                    DBConection.CloseDb();

                    MessageBox.Show("Читатель был успешно удален","Удаление",MessageBoxButtons.OK,MessageBoxIcon.Information);


                }
                catch(Exception ex)
                {
                    MessageBox.Show("Возникла ошибка при удалении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Ошибка при подключении", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        public static int phone_reader (string Phone)
        {

            int id = 0;
            try
            {

                if (DBConection.ConectionDB())
                {
                    DBConection.myCommand.CommandText = "SELECT ReaderID FROM Readers WHERE Phone = @Phone ";
                    DBConection.myCommand.CommandType = CommandType.Text;
                    DBConection.myCommand.Parameters.Clear();

                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Phone", SqlDbType.NVarChar, 11)).Value = Phone;

                    SqlDataReader reader = DBConection.myCommand.ExecuteReader();

                    if (reader.Read())
                    {
                        id = reader.GetInt32(0);
                     
                       
                    }

                    reader.Close();
                }
         

            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка");
            } 

            return id;
        }


        public static void Edit_reader(int id_reader,string LastName, string FirstNam, string Patronymic, string Class, DateTime birthDate, string Street, string House, string Apartment, string Phone)
        {
            if (DBConection.ConectionDB())
            {

                try
                {
                   
                   
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.CommandText = "UpdateReader";
                    DBConection.myCommand.Parameters.Clear();

                    DBConection.myCommand.Parameters.Add(new SqlParameter("@ReaderID", SqlDbType.Int)).Value = id_reader;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@LastName",SqlDbType.NVarChar,50)).Value=LastName;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 50)).Value = FirstNam;
                    DBConection.myCommand.Parameters.Add(new SqlParameter ("@Patronymic", SqlDbType.NVarChar, 50)).Value=Patronymic;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Class", SqlDbType.NVarChar, 20)).Value = Class;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@BirthDate", SqlDbType.Date)).Value = birthDate;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Street", SqlDbType.NVarChar, 100)).Value = Street;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@House", SqlDbType.NVarChar, 10)).Value = House;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Apartment", SqlDbType.NVarChar, 10)).Value = Apartment;
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@Phone",SqlDbType.NVarChar,20)).Value = Phone;
                    DBConection.myCommand.ExecuteNonQuery();
                    DBConection.CloseDb();

                    MessageBox.Show("Данные о читателе успешно обновлены!", "Обновление", MessageBoxButtons.OK, MessageBoxIcon.Information);


                }
               catch (Exception ex)
                {
                    MessageBox.Show("Произошла ошибка при редактирование: "+ex.Message);
                }

            }
            else
            {

                MessageBox.Show("Ошибка при подключении");
            }

        }


        static public int number_readers(int year)
        {
            int counter_readers = 0;

            if (DBConection.ConectionDB())
            {
                try
                {
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandType = CommandType.Text;
                    DBConection.myCommand.CommandText = "SELECT BirthDate FROM Readers WHERE YEAR(BirthDate) = @BirthDate";
                    DBConection.myCommand.Parameters.Add(new SqlParameter("@BirthDate", SqlDbType.Int)).Value = year;

                    SqlDataReader reader = DBConection.myCommand.ExecuteReader();

                    while (reader.Read())
                    {
                        counter_readers++;
                    }

                    reader.Close();
                    DBConection.CloseDb();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Ошибка при подключении", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return counter_readers;
        }



    }
}
