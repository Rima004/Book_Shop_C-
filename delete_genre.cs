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
    public partial class delete_genre : Form
    {
        public delete_genre()
        {
            InitializeComponent();

            Name_ComboBox1.DataSource = Genres.delete_genre_views();
            Name_ComboBox1.DisplayMember = "GenreName";
            Name_ComboBox1.ValueMember = "GenreID";
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {

            int selectedGenreID = Convert.ToInt32(Name_ComboBox1.SelectedValue);


            DialogResult result = MessageBox.Show("Вы хотите удалить: " + Name_ComboBox1.Text + "\n Вы уверены?",
                                                   "Удалить",
                                                   MessageBoxButtons.YesNo,
                                                   MessageBoxIcon.Question);

           
            if (result == DialogResult.Yes)
            {
               
                Genres.delete_genre(selectedGenreID);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
