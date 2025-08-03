using Microsoft.Data.SqlClient;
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
    public partial class Add_user : Form
    {
        public Add_user()
        {
            InitializeComponent();
            RoleComboBox.Items.Clear();
            RoleComboBox.Items.Add("Admin");
            RoleComboBox.Items.Add("Accountant");
            RoleComboBox.Items.Add("Librarian");
            RoleComboBox.SelectedIndex = 0; 
        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string username = Username.Text.Trim();
            string password = Password.Text.Trim();
            string role = RoleComboBox.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(role))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.");
                return;
            }

            if (DBConection.ConectionDB())
            {
               
                SqlTransaction transaction = DBConection.myConnection.BeginTransaction();

                try
                {
                    DBConection.myCommand.Transaction = transaction;
                    DBConection.myCommand.CommandType = CommandType.Text;
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandText = "INSERT INTO Users (Username, Password, Role) VALUES (@Username, @Password, @Role)";
                    DBConection.myCommand.Parameters.AddWithValue("@Username", username);
                    DBConection.myCommand.Parameters.AddWithValue("@Password", password); // В реальных проектах — хешируй
                    DBConection.myCommand.Parameters.AddWithValue("@Role", role);

                    DBConection.myCommand.ExecuteNonQuery();
                    transaction.Commit();

                    MessageBox.Show("Пользователь успешно добавлен.");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Ошибка при добавлении пользователя: " + ex.Message);
                }
                finally
                {
                    DBConection.CloseDb();
                }
            }
        }
    }
}
