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
    public partial class Genre_add : Form
    {
        public Genre_add()
        {
            InitializeComponent();
        }

       
        private bool Check_text(string s)
        {

            if (string.IsNullOrWhiteSpace(s) || Regex.IsMatch(s, @"^\d+$"))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            bool flag = Check_text(textBox1.Text);
            if (!flag)
            {
                MessageBox.Show("Должны быть символы и без переохода строки", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Clear();
                textBox1.Focus();
            }
            else { 
                
                Genres.Add_genre(textBox1.Text);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }

              
        }
    }
}
