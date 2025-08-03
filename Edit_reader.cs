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
    public partial class Edit_reader : Form
    {
        int id=0;
        int index_row = 0;
        public Edit_reader(string LastName, string FirstNam, string Patronymic, string Class, DateTimePicker birthDate, string Street, string House, string Apartment, string Phone)
        {
            InitializeComponent();

            lastName_txt.Text = LastName;
            FirstName_txt.Text = FirstNam;
            Patranomyc_txt.Text = Patronymic;
            dateTimePicker1.Value = birthDate.Value;
            street_txt.Text = Street;
            house_txt.Text = House;
            apartment_txt.Text = Apartment;
            Phone_txt.Text = Phone;
            class_txt.Text = Class;
            id = Readers.phone_reader(Phone);


            for (int i = 0; i < Readers.readers_set.Tables[0].Rows.Count; i++)
            {
                if (Readers.readers_set.Tables[0].Rows[i][8].ToString() == Phone)
                {

                    index_row = i;
                }

            }
          
        }

        private bool CheckBirthDate()
        {
            DateTime birthDate = dateTimePicker1.Value;
            DateTime today = DateTime.Today;

            int age = today.Year - birthDate.Year;

            if (birthDate.Date > today.AddYears(-age))
            {
                age--;
            }

            if (age < 5 || age > 19)
            {
                MessageBox.Show("Возраст должен быть от 5 до 19 лет!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateTimePicker1.Focus();
                return false;
            }

            return true;
        }

      
        
        //Пустая строка или нет
        private bool Empty_string()
        {
            if (!string.IsNullOrEmpty(lastName_txt.Text) && !string.IsNullOrEmpty(FirstName_txt.Text)
                && !string.IsNullOrEmpty(Patranomyc_txt.Text) && !string.IsNullOrEmpty(class_txt.Text) && !string.IsNullOrEmpty(street_txt.Text) && !string.IsNullOrEmpty(house_txt.Text)
                && !string.IsNullOrEmpty(apartment_txt.Text) && !string.IsNullOrEmpty(Phone_txt.Text))
            {
                return true;
            }
            else
            {MessageBox.Show("Заполните все строки","Ошибка",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
                
            }
            }
       
        

        private void lastName_txt_Leave(object sender, EventArgs e)
        {
            if(!Regex.IsMatch(lastName_txt.Text, @"^[a-zA-Zа-яА-ЯёЁ\- ]+$") )
            {
                MessageBox.Show("Только буквы должны быть в фамилии", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lastName_txt.Focus();
            }
           
              
        }

        private void FirstName_txt_Leave(object sender, EventArgs e)
        {
            if(!Regex.IsMatch(FirstName_txt.Text, @"^[a-zA-Zа-яА-ЯёЁ\- ]+$"))
            {
                MessageBox.Show("Только буквы должны быть в име", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FirstName_txt.Focus();
            }
        }

        private void Patranomyc_txt_Leave(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(Patranomyc_txt.Text, @"^[a-zA-Zа-яА-ЯёЁ\- ]+$"))
            {
                MessageBox.Show("Только буквы должны быть в отчестве", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Patranomyc_txt.Focus();
            }
        }

        private void Phone_txt_Leave(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(Phone_txt.Text, @"^\d{3}-\d{3}-\d{3}$"))
            {
                MessageBox.Show("Формат номера неверный!\nВерный формат: 000-000-000", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Phone_txt.Focus();
            }

            int counter =0;

            DataTable dt = Readers.readers_set.Tables[0];

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string phone = dt.Rows[i][8].ToString();

                if (phone.Equals(Phone_txt.Text))
                {
                    if (i != index_row)
                    {

                       MessageBox.Show("Номера не могут повторятся ", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                   }
                }

                

            }


        }

        private bool check_number()
        {
            if(Regex.IsMatch(apartment_txt.Text,@"^\d+$") && Regex.IsMatch(house_txt.Text, @"^\d+$"))
               {
                return true;

            }
            else
            {  
                
                MessageBox.Show("Номер квартиры и дома содержат только цифры", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
              
             
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
          bool number = check_number();
          bool string_empty = Empty_string();
          bool birth_date = CheckBirthDate();

            if(number && string_empty && birth_date)
            {
                DateTime date_birth = dateTimePicker1.Value.Date;
                
                Readers.Edit_reader(id,lastName_txt.Text,FirstName_txt.Text,Patranomyc_txt.Text,class_txt.Text,date_birth,street_txt.Text,house_txt.Text,apartment_txt.Text,Phone_txt.Text);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }


        }

        private void delete_reader_button_Click(object sender, EventArgs e)
        {
            bool string_empty = Empty_string();
            if (string_empty)
            {
              DialogResult result =   MessageBox.Show("Вы уверены что хотите удалить читателя с именем " + lastName_txt.Text, "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                 if(result == DialogResult.Yes)
                {
                    Readers.delete_reader(id);
                    this.DialogResult = DialogResult.OK;
                    this.Close();

                }

            }
            

        }
    }
}
