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
    public partial class Books_Author : Form
    {

        private string role;
        public Books_Author(string user)
        {
            InitializeComponent();
            role = user;

            switch (role)
            {

                case "admin":
                    break;
                case "accountant":
                    add.Enabled = false;
                    toggle_mode.Hide();

                    break;
                case "librarian":

                    break;
            }
            get_data();
            last_table.MultiSelect = false;




        }



        private void get_data()
        {
            try
            {
                last_table.DataSource = null;
                last_table.Rows.Clear();
                last_table.Columns.Clear();

                Laast_table.get_table();

                if (Laast_table.table_author_book.Tables.Count > 0)
                {
                    last_table.DataSource = Laast_table.table_author_book.Tables[0];
                    last_table.Columns["BookID"].Visible = false;
                    last_table.Columns["AuthorID"].Visible = false;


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

        private void add_Click(object sender, EventArgs e)
        {
            Add_last last_1 = new Add_last();

            DialogResult result = last_1.ShowDialog();
            if (result == DialogResult.OK)
            {

                get_data();

            }
        }

        private void last_table_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (toggle_mode.Checked)
            {
                int id_book = Convert.ToInt32(last_table.SelectedRows[0].Cells[0].Value);
                int id_author = Convert.ToInt32(last_table.SelectedRows[0].Cells[2].Value);
                Edit_Last edit_Last = new Edit_Last(id_book,id_author);
                DialogResult result = edit_Last.ShowDialog();
                if (result == DialogResult.OK) { get_data(); }
            }
        }

        private void UpdateRowHeaders()
        {
            for (int i = 0; i < last_table.Rows.Count; i++)
            {
                last_table.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }

        private void last_table_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            for (int i = e.RowIndex; i < e.RowIndex + e.RowCount; i++)
            {
                last_table.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }

        private void last_table_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            UpdateRowHeaders();
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            string filterText = guna2TextBox1.Text.Trim().Replace("'", "''");

            string filter = $"Title LIKE '%{filterText}%' OR " +
                            $"Initials LIKE '%{filterText}%' OR " +
                            $"[Last Name] LIKE '%{filterText}%' OR " +
                            $"[First Name] LIKE '%{filterText}%'";

            if (last_table.DataSource is DataTable table)
            {
                table.DefaultView.RowFilter = filter;
            }
        }
    }
}
