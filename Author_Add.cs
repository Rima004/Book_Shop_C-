using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bd_1
{
    public partial class Author_Add : Form
    {
        public Author_Add()
        {
            InitializeComponent();
        }

        private void First_Name_txt_Leave(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(First_Name_txt.Text, @"^[A-Za-zА-Яа-яЁё]+$"))
            {
                MessageBox.Show("Допустимы только буквы без пробелов и спецсимволов.");
                First_Name_txt.Focus();
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(textBox1.Text, @"^[A-Za-zА-Яа-яЁё]+$"))
            {
                MessageBox.Show("Допустимы только буквы без пробелов и спецсимволов.");
                textBox1.Focus();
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

        private bool check()
        {
            if(string.IsNullOrEmpty(Initials_txt.Text) || string.IsNullOrEmpty(First_Name_txt.Text) || string.IsNullOrEmpty(textBox1.Text))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private void Author_Add_button_Click(object sender, EventArgs e)
        {
            if (check())
            {
                if (class_author.check_author(First_Name_txt.Text, textBox1.Text, Initials_txt.Text))
                {
                    class_author.add_author(First_Name_txt.Text, textBox1.Text, Initials_txt.Text);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Такой автор уже существует");
                }

            }
            else
            {
                MessageBox.Show("Все поля должны быть заполнены");
            }
        }
    }
}
