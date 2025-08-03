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
    public partial class Authors : Form
    {
        private string role;
        public Authors(string r)
        {
            InitializeComponent();
            role = r;
            class_author.Get_data();
          
            authors_view.Columns.Clear();
            authors_view.MultiSelect = false;
            authors_view.DataSource = class_author.table_authours.Tables[0];
            authors_view.Columns["Id"].Visible = false;
            switch (role)
            {

                case "admin":
                    break;
                case "accountant":
                    add_authour.Enabled = false;
                    Edit_Author.Hide();

                    break;
                case "librarian":

                    break;
            }
        }

        private void authors_view_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void get_data()
        {
            try
            {
                authors_view.DataSource = null;
                authors_view.Rows.Clear();
                authors_view.Columns.Clear();

                class_author.Get_data();

                if (class_author.table_authours.Tables.Count > 0)
                {
                    authors_view.DataSource = class_author.table_authours.Tables[0];
                   
                    authors_view.Columns["Id"].Visible = false;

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
            for (int i = 0; i < authors_view.Rows.Count; i++)
            {
                authors_view.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }



        private void authors_view_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {

            for (int i = e.RowIndex; i < e.RowIndex + e.RowCount; i++)
            {
                authors_view.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }

        private void authors_view_RowUnshared(object sender, DataGridViewRowEventArgs e)
        {
            UpdateRowHeaders();
        }

        private void add_authour_Click(object sender, EventArgs e)
        {
            Author_Add new_a = new Author_Add();
            DialogResult result = new_a.ShowDialog();
            if (result == DialogResult.OK) {

                get_data();
            }


        }

        private void Edit_Author_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void authors_view_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if(Edit_Author.Checked == true)
            {
                
                Edit_Author new_edit = new Edit_Author(Convert.ToInt32(authors_view.SelectedRows[0].Cells[0].Value), authors_view.SelectedRows[0].Cells[1].Value.ToString(), authors_view.SelectedRows[0].Cells[2].Value.ToString(), authors_view.SelectedRows[0].Cells[3].Value.ToString());
               DialogResult result = new_edit.ShowDialog();
                if (result == DialogResult.OK) {

                    get_data();
                
                }
            }
        }

        private void Search_TextChanged(object sender, EventArgs e)
        {

            string filter = $"[First Name] LIKE '%{Search.Text}%' OR [Last Name] LIKE '%{Search.Text}%' OR [Initials] LIKE '%{Search.Text}%'";
            (authors_view.DataSource as DataTable).DefaultView.RowFilter = filter;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form_Report new_form = new Form_Report();
            new_form.Show();
        }

        private void statistics_authors_Click(object sender, EventArgs e)
        {
            Statistics_Author statistics = new Statistics_Author();
            statistics.Show();

        }
    }
}
