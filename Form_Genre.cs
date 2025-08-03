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
    public partial class Form_Genre : Form
    {
        public Form_Genre(string role)
        {
            InitializeComponent();
       
            genresGrid.AutoGenerateColumns = true;
            get_data();

            switch (role)
            {

                case "admin":
                    break;
                case "accountant":
                    button1.Enabled = false;
                    delete_genre.Enabled = false;
                    edit_genre.Enabled = false;
                   
                    break;
                case "librarian":
                    edit_genre.Enabled = false;
                    break;
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void get_data()
        {
            try
            {
                genresGrid.DataSource = null;
                genresGrid.Rows.Clear();
                genresGrid.Columns.Clear();

                Genres.get_Genres();

                if (Genres.genres.Tables.Count > 0)
                {
                    genresGrid.DataSource = Genres.genres.Tables[0];
                    genresGrid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
                    genresGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }
                else
                {
                    MessageBox.Show("Нет данных для отображения.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }




       
        private void UpdateRowHeaders()
        {
            for (int i = 0; i < genresGrid.Rows.Count; i++)
            {
                genresGrid.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }

      

        private void button1_Click(object sender, EventArgs e)
        {

            Genre_add new_genre = new Genre_add();
            if (new_genre.ShowDialog() == DialogResult.OK)
            {
                get_data();
            }


        }

        private void delete_genre_Click(object sender, EventArgs e)
        {
            delete_genre d_genre = new delete_genre();
            if (d_genre.ShowDialog() == DialogResult.OK)
            {
                get_data();
            }
        }

        private void edit_genre_Click(object sender, EventArgs e)
        {
            edit_genre edit = new edit_genre();
            if (edit.ShowDialog() == DialogResult.OK)
            {
                get_data();
            }

        }

        private void genresGrid_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            for (int i = e.RowIndex; i < e.RowIndex + e.RowCount; i++)
            {
                genresGrid.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }

        private void genresGrid_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            UpdateRowHeaders();

        }

        private void rapot_genre_Click(object sender, EventArgs e)
        {
           Reports reports = new Reports();
            reports.Show();
        }

        private void tableLayoutPanel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
