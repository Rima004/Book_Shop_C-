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
    public partial class edit_genre : Form
    {
        public edit_genre()
        {
            InitializeComponent();
            Name_edit.DataSource = Genres.delete_genre_views();
            Name_edit.DisplayMember = "GenreName";
            Name_edit.ValueMember = "GenreID";
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            int selectedGenreID = Convert.ToInt32(Name_edit.SelectedValue);

            if (string.IsNullOrEmpty(New_Name.Text))
            {
                MessageBox.Show("Вы не ввели новое имя жанра!", "Ошибка");
            }
            else
            {
                DialogResult result = MessageBox.Show("Вы хотите изменить название жанра: " + Name_edit.Text + "\n Вы уверены?",
                                                       "Удалить",
                                                       MessageBoxButtons.YesNo,
                                                       MessageBoxIcon.Question);


                if (result == DialogResult.Yes)
                {

                    Genres.edit_genre(selectedGenreID,New_Name.Text);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
    }
}
