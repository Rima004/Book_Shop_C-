using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace bd_1
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            guna2TextBoxPassword.PasswordChar = '•';
        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            help_login help_1 = new help_login();
            help_1.Show();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string username = guna2TextBoxUsername.Text.Trim();
            string password = guna2TextBoxPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                if (DBConection.ConectionDB())
                {
                    DBConection.myCommand.CommandType = CommandType.Text;
                    DBConection.myCommand.Parameters.Clear();
                    DBConection.myCommand.CommandText = "SELECT Role FROM Users WHERE Username = @username AND Password = @password";

                    DBConection.myCommand.Parameters.AddWithValue("@username", username);
                    DBConection.myCommand.Parameters.AddWithValue("@password", password);
                   object result = DBConection.myCommand.ExecuteScalar();

                        if (result != null)
                        {
                            string role = result.ToString();

                            MessageBox.Show($"Welcome, {username}! Your role is {role}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                           
                  
                                        Main enter = new Main(role.ToLower());
                                       enter.Show();
                               
                               

                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
