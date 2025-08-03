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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace bd_1
{
    public partial class Delete_user : Form
    {
        public Delete_user()
        {
            InitializeComponent();
            DataTable dt = new DataTable();

            if (DBConection.ConectionDB())
            {
                try
                {
                    DBConection.myCommand.CommandType = CommandType.Text;
                    DBConection.myCommand.CommandText = "SELECT Username + ' (' + Role + ')' AS Name, Id FROM Users";
                    DBConection.myadapter.SelectCommand = DBConection.myCommand;
                    DBConection.myadapter.Fill(dt);

                    RoleComboBox.DataSource = dt;
                    RoleComboBox.DisplayMember = "Name";  
                    RoleComboBox.ValueMember = "Id";       
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке пользователей: " + ex.Message);
                }
                finally
                {
                    DBConection.CloseDb();
                }
            }
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (RoleComboBox.SelectedValue == null)
            {
                MessageBox.Show("Пожалуйста, выберите пользователя для удаления.");
                return;
            }

            int userId = Convert.ToInt32(RoleComboBox.SelectedValue);

            if (DBConection.ConectionDB())
            {
                SqlTransaction transaction = DBConection.myConnection.BeginTransaction();

                try
                {
                    DBConection.myCommand.Transaction = transaction;
                    DBConection.myCommand.CommandType = CommandType.Text;
                    DBConection.myCommand.CommandText = "DELETE FROM Users WHERE Id = @Id";
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.Parameters.AddWithValue("@Id", userId);

                    int rowsAffected = DBConection.myCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        transaction.Commit();
                        MessageBox.Show("Пользователь успешно удалён.");
                        this.Close(); 
                    }
                    else
                    {
                        transaction.Rollback();
                        MessageBox.Show("Удаление не выполнено. Пользователь не найден.");
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Ошибка при удалении: " + ex.Message);
                }
                finally
                {
                    DBConection.CloseDb();
                }
            }
        }
    }
}
