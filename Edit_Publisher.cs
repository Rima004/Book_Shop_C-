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
    public partial class Edit_Publisher : Form
    {
        int index_row = 0;
        int id = 0;

        public Edit_Publisher(string name_p,string city,string phone)
        {
           
            InitializeComponent();
            Name_txt.Text = name_p;
            City_txt.Text = city;
            Phone_txt.Text = phone;
            id = Publishers.get_id(phone);
      
            for (int i = 0; i < Publishers.publisher.Tables[0].Rows.Count; i++)
            {
                if (Publishers.publisher.Tables[0].Rows[i][2].ToString() == phone)
                {

                    index_row = i;
                }

            }
        
        }

        private bool IsEmpty()
        {
            if (string.IsNullOrEmpty(Name_txt.Text) || string.IsNullOrEmpty(City_txt.Text) || string.IsNullOrEmpty(Phone_txt.Text))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void Phone_txt_Leave(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(Phone_txt.Text, @"^\d{3}-\d{3}-\d{3}$"))
            {
                MessageBox.Show("Формат номера неверный!\nВерный формат: 000-000-000", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Phone_txt.Focus();
            }


            DataTable dt = Publishers.publisher.Tables[0];

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string phone = dt.Rows[i][2].ToString();

                if (phone.Equals(Phone_txt.Text))
                {
                    if (i != index_row)
                    {

                        MessageBox.Show("Номера не могут повторятся ", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Phone_txt.Focus();
                    }
                }



            }
        }

        private void Name_txt_Leave(object sender, EventArgs e)
        {
            DataTable dt = Publishers.publisher.Tables[0];

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i][0].ToString() == Name_txt.Text)
                {
              
                    if (i != index_row)
                    {
                        MessageBox.Show("Уже существует издательство с данным названием");
                        Name_txt.Focus();

                    }
                }

            }
        }

        private void City_txt_Leave(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(City_txt.Text, @"^[a-zA-Zа-яА-ЯёЁ\- ]+$"))
            {
                MessageBox.Show("В имени города не могут быть цифры", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                City_txt.Focus();
            }
        }

        private void delete_publisher_button_Click(object sender, EventArgs e)
        {
            Publishers.delete_publisher(id);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void edit_Click(object sender, EventArgs e)
        {
            if(!IsEmpty())
            {
                Publishers.update_publisher(id, Name_txt.Text, City_txt.Text, Phone_txt.Text);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Все поля должны быть заполнены");
            }
        }
    }
}
