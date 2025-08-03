using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace bd_1
{
   
    public partial class Form_bookAdd : Form
    {
        string imagePath ="";
        public Form_bookAdd( )
        {
            
            InitializeComponent();
            DataTable view_publishers = new DataTable();
            try
            {
                Boolean flag = DBConection.ConectionDB();
                if (flag)
                {
                    DBConection.myCommand.CommandText = "SELECT * FROM ViewPublishers";
                    DBConection.myadapter.SelectCommand = DBConection.myCommand;
                    DBConection.myadapter.Fill(view_publishers);
                    publisher.DataSource = view_publishers;
                    publisher.DisplayMember = "PublisherName";
                    publisher.ValueMember = "PublisherID";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка");
            }


            geners.DataSource = Genres.delete_genre_views();
            geners.DisplayMember = "GenreName";
            geners.ValueMember = "GenreID"; 
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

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




        private void textBox1_Leave(object sender, EventArgs e)
        {
         bool flag = Check_text(title_txt.Text);
            if(!flag)
            {
                MessageBox.Show("Должны быть символы и без переохода строки", "Ошибка",MessageBoxButtons.OK,MessageBoxIcon.Error);
                title_txt.Clear();
                title_txt.Focus();
            }
        }

  
       private bool check_combox()
        {
  

            if(geners.SelectedIndex != -1 && publisher.SelectedIndex != -1)
            {
                return true;
            }
            else { return false; }
        }

       

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedPath = openFileDialog1.FileName;
                string fileName = Path.GetFileName(selectedPath);
                string targetPath = Path.Combine(@"E:\С#\bd_1\Images", fileName);

                try
                {
                  
                    if (!string.Equals(Path.GetFullPath(selectedPath), Path.GetFullPath(targetPath), StringComparison.OrdinalIgnoreCase))
                    {
                        File.Copy(selectedPath, targetPath, overwrite: true);
                    }

                    imagePath = targetPath;
                }
                catch (IOException ex)
                {
                    MessageBox.Show("Ошибка при копировании файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Book_Add_button_Click(object sender, EventArgs e)
        {
            try

            {
               
                    int year = dateTimePicker1.Value.Year;
                    decimal price = Convert.ToDecimal(price_txt.Text);
                    price = Math.Round(price, 2);
                    int g_id = Convert.ToInt32(geners.SelectedValue);
                    int p_id = Convert.ToInt32(publisher.SelectedValue);
                    if ( check_combox() && !string.IsNullOrEmpty(price_txt.Text))
                    {
       
                        books.Add_alement(title_txt.Text,p_id,year,price,g_id, imagePath);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                
              
            }
            catch (Exception ex)
            {
                MessageBox.Show("Возникла ошибка при добавлении: " + ex.Message);
            }

        }
    }
    }
