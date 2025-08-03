using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using MySqlConnector;

namespace bd_1
{
    internal class DBConection
    {

       const string DB_Conection = @"Data Source=DESKTOP-50L2KCQ\SQLEXPRESS;Initial Catalog = INDIVIDUAL_3; Integrated Security = True; Encrypt=False;";


        static public SqlDataAdapter myadapter;
        static public SqlConnection myConnection;
        static public SqlCommand myCommand;


        public  static bool ConectionDB()
        {
            try
            {
                myConnection = new SqlConnection(DB_Conection);
                myConnection.Open();
                myCommand = new SqlCommand();
                myCommand.Connection = myConnection;
                myadapter = new SqlDataAdapter(myCommand);
                return true;
             
            }
            catch
            {
                MessageBox.Show("Ошибка при подклбчение к базе данных");
                return false;
            }
        }

        public static void CloseDb()
        {
            myConnection.Close();
        }

        public static SqlConnection getConnection()
        {
            return myConnection;
        }
    }
}
