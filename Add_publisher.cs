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
    public partial class Add_Publisher : Form
    {
        public Add_Publisher()
        {
            InitializeComponent();
        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private bool IsEmpty()
        {
            if(string.IsNullOrEmpty(Name_txt.Text)|| string.IsNullOrEmpty(City_txt.Text)||string.IsNullOrEmpty(Phone_txt.Text))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    


        private void Publisher_Add_button_Click(object sender, EventArgs e)
        {
            if(!IsEmpty())
            {
                Publishers.Add_publisher(Name_txt.Text,Phone_txt.Text,City_txt.Text);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Все поля должны быть заполнены!","Ошибка",MessageBoxButtons.OK,MessageBoxIcon.Error);  
            }
        }

        private void Phone_txt_Leave(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(Phone_txt.Text, @"^\d{3}-\d{3}-\d{3}$"))
            {
                MessageBox.Show("Формат номера неверный!\nВерный формат: 000-000-000", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Phone_txt.Focus();
            }

  

            for (int i=0; i<Publishers.publisher.Tables[0].Rows.Count;i++)
            {
                if (Publishers.publisher.Tables[0].Rows[i][2].ToString().Equals(Phone_txt.Text))
                {
                    MessageBox.Show("Номера недолжны совпадать","Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Phone_txt.Focus();
                }
            }
        }

        private void City_txt_Leave(object sender, EventArgs e)
        {
           if (!Regex.IsMatch(City_txt.Text, @"^[a-zA-Zа-яА-ЯёЁ\- ]+$"))
            {
                MessageBox.Show("В имени города не могут быть цифры","Ошибка",MessageBoxButtons.OK,MessageBoxIcon.Error);
                City_txt.Focus();
            }
        }

        private void City_txt_TextChanged(object sender, EventArgs e)
        {

        }

        private void Name_txt_Leave(object sender, EventArgs e)
        {
            if (!Publishers.check_name(Name_txt.Text))
            {
                MessageBox.Show("Имена у издательств должны быть разные");
                Name_txt.Focus();
            }
        }
    }
}
