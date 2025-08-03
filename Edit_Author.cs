using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace bd_1
{
    public partial class Edit_Author : Form
    {
        private static int id_edit;

 
        public Edit_Author(int id ,string F_N, string L_N,string I)
        {
            InitializeComponent();
            id_edit = id;
            Last_name_txt.Text = L_N;
            First_Name_txt.Text = F_N;
            Initials_txt.Text = I;




        }

        private bool check_string()
        {
            if(string.IsNullOrEmpty(Last_name_txt.Text) || string.IsNullOrEmpty(First_Name_txt.Text) || string.IsNullOrEmpty(Initials_txt.Text))
            {

                return false;
            }
            else
            {
                return true;
            }
        }

        private void Edit_Author_Load(object sender, EventArgs e)
        {

        }

        private void edit_Click(object sender, EventArgs e)
        {
            if (!check_string())
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            for (int i = 0; i < class_author.table_authours.Tables[0].Rows.Count; i++)
            {
                string firstName = class_author.table_authours.Tables[0].Rows[i][1].ToString();
                string lastName = class_author.table_authours.Tables[0].Rows[i][2].ToString();
                string inis = class_author.table_authours.Tables[0].Rows[i][3].ToString();

                string authorId = class_author.table_authours.Tables[0].Rows[i][0].ToString();

                if (lastName == Last_name_txt.Text &&
                    firstName == First_Name_txt.Text &&
                    inis == Initials_txt.Text &&
                    authorId != id_edit.ToString())
                {
                    MessageBox.Show("Уже существует такой автор");
                    return; 
                }
            }

            class_author.update_author(id_edit, First_Name_txt.Text, Last_name_txt.Text, Initials_txt.Text);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }


        private void delete_author_button_Click(object sender, EventArgs e)
        {
           DialogResult result =  MessageBox.Show("Вы уверены что хотите удалить?","Question",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if (result == DialogResult.Yes) { 
            
                     class_author.delete_author(id_edit);
                this.DialogResult = DialogResult.OK;
                this.Close();

            }
        }

        private void First_Name_txt_Leave(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(First_Name_txt.Text, @"^[A-Za-zА-Яа-яЁё]+$"))
            {
                MessageBox.Show("Допустимы только буквы без пробелов и спецсимволов.");
                First_Name_txt.Focus();
            }
        }

        private void Last_name_txt_Leave(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(Last_name_txt.Text, @"^[A-Za-zА-Яа-яЁё]+$"))
            {
                MessageBox.Show("Допустимы только буквы без пробелов и спецсимволов.");
                First_Name_txt.Focus();
            }
        }

        private void Initials_txt_Leave(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(Initials_txt.Text, @"^[A-Za-zА-Яа-яЁё\-'\.\s]+$"))
            {
                MessageBox.Show("Допустимы только буквы без пробелов и спецсимволов.");
                Initials_txt.Focus();
            }
        }
    }
}
