using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Management;
using System.Windows.Forms;

namespace bd_1
{
    internal class class_author
    {
        public static DataSet table_authours = new DataSet();

        public static void Get_data()
        {
            table_authours = new DataSet();

            if(DBConection.ConectionDB())
            {
                try
                {
                    DBConection.myCommand.CommandType = CommandType.Text;
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandText = "SELECT * FROM View_AuthorInfo";
                    DBConection.myadapter.SelectCommand = DBConection.myCommand;
                    DBConection.myadapter.Fill(table_authours);

                    table_authours.Tables[0].Columns[0].ColumnName = "Id";
                    table_authours.Tables[0].Columns[1].ColumnName = "Last Name";
                    table_authours.Tables[0].Columns[2].ColumnName = "First Name";

                    DBConection.CloseDb();
                }
                catch
                {
                    MessageBox.Show("Возникла ошибка");
                }

            }
            else
            {
                MessageBox.Show("Ошибка при подклбчении ");
            }
        }



        public static void add_author(string First_Name,string Last_Name,string Ini) {


            if (DBConection.ConectionDB())
            {

                try
                {
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandText = "AddAuthor";

                    DBConection.myCommand.Parameters.AddWithValue("@FirstName", First_Name);
                    DBConection.myCommand.Parameters.AddWithValue("@LastName", Last_Name);
                    DBConection.myCommand.Parameters.AddWithValue("@Initials", Ini);
                    DBConection.myCommand.ExecuteNonQuery();
                    DBConection.CloseDb();
                    MessageBox.Show("Новый автор успешно добавлен!");




                }
                catch
                {
                    MessageBox.Show("Произошла ошибка при добавление","Ошибка",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }


            }
            else
            {
                MessageBox.Show("Ошибка при подклбчении");
            }


                


        } 
        
        public static bool check_author(string First_Name, string Last_Name, string Ini) {

            if (DBConection.ConectionDB())
            {
                try
                {
                    DBConection.myCommand.CommandType = CommandType.Text;
                    DBConection.myCommand.CommandText = "SELECT AuthorID FROM Authors WHERE FirstName = @FirstName AND LastName = @LastName AND Initials = @Initials";

                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.Parameters.AddWithValue("@FirstName", First_Name);
                    DBConection.myCommand.Parameters.AddWithValue("@LastName", Last_Name);
                    DBConection.myCommand.Parameters.AddWithValue("@Initials", Ini);

                   Microsoft.Data.SqlClient.SqlDataReader result =DBConection.myCommand.ExecuteReader();

                    if (result.HasRows)
                    {
                        DBConection.CloseDb();
                             return false;
                    }
                


                }
                catch
                {
                    MessageBox.Show("Ошибка при поиске");
                }

            }
            DBConection.CloseDb();
            return true;
           

        }



        public static void delete_author(int id)
        {

            if (DBConection.ConectionDB())
            {


                try
                {
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandText = "DeleteAuthorByID";

                    DBConection.myCommand.Parameters.AddWithValue("@AuthorID", id);
                    DBConection.myCommand.ExecuteNonQuery();
                    DBConection.CloseDb();
                    MessageBox.Show("Автор успешно удален!");




                }
                catch
                {
                    MessageBox.Show("Произошла ошибка при добавление", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }



            }
            else
            {
                MessageBox.Show("Ошибка при подклбчении");
            }
        }



        public static void update_author(int id, string L_N, string F_N, string In)
        {

            if (DBConection.ConectionDB())
            {

                try
                {
                    DBConection.myCommand.CommandType = CommandType.StoredProcedure;
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandText = "UpdateAuthor";
                    DBConection.myCommand.Parameters.AddWithValue("@AuthorID", id);
                    DBConection.myCommand.Parameters.AddWithValue("@FirstName", F_N);
                    DBConection.myCommand.Parameters.AddWithValue("@LastName", L_N);
                    DBConection.myCommand.Parameters.AddWithValue("@Initials", In);
                    DBConection.myCommand.ExecuteNonQuery();
                    DBConection.CloseDb();
                    MessageBox.Show("Автор успешно редактирован");




                }
                catch
                {
                    MessageBox.Show("Произошла ошибка при добавление", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }
            else
            {
                MessageBox.Show("Ошибка при подклбчении");
            }



        }


        public static DataTable chart1()
        {  DataTable view_chart1 = new DataTable();

            if (DBConection.ConectionDB())
            {
                try
                {
                    DBConection.myCommand.CommandType = CommandType.Text;
                    DBConection.myCommand.CommandText = "SELECT * FROM AuthorBookCount";

                  

                    Microsoft.Data.SqlClient.SqlDataReader result = DBConection.myCommand.ExecuteReader();

                    string Full_Name = "first and last name";
                    Type column = result.GetFieldType(1);

                    view_chart1.Columns.Add(Full_Name, column);
                    string column_2 = "Count Book";
                    Type column2 = result.GetFieldType(4);

                    view_chart1.Columns.Add(column_2, column2);


                    while (result.Read())
                    {
                        string Name_A = result.GetValue(1).ToString()+" "+ result.GetValue(2).ToString();
                        int count = Convert.ToInt32(result.GetValue(4));
                        view_chart1.Rows.Add(Name_A, count);


                        
                    }

                }
                catch
                {
                    MessageBox.Show("Произошла ошибка при добавление", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }
            else
            {
                MessageBox.Show("Ошибка при подклбчении");
            }


            return view_chart1;
        } 

        


    }

  

}
