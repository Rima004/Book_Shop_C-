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
    public partial class Publisher_Form : Form
    {
        public Publisher_Form(string role)
        {
            InitializeComponent();

            switch (role)
            {

                case "admin":
                    break;
                case "accountant":
                    add_reader.Enabled = false;
                    toggle_mode.Hide();
                    label1.Hide();
                  
                    break;
                case "librarian":

                    break;
            }

            publishers_table_grid.Columns.Clear();

            Publishers.Get_publishers();


            publishers_table_grid.MultiSelect = false;
            publishers_table_grid.DataSource = Publishers.publisher.Tables[0];

        }

      

        private void UpdateRowHeaders()
        {
            for (int i = 0; i < publishers_table_grid.Rows.Count; i++)
            {
                publishers_table_grid.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }

        private void get_data()
        {
            try
            {
                publishers_table_grid.DataSource = null;
                publishers_table_grid.Rows.Clear();
                publishers_table_grid.Columns.Clear();

                Publishers.Get_publishers();

                if (Publishers.publisher.Tables.Count > 0)
                {
                    publishers_table_grid.DataSource = Publishers.publisher.Tables[0];
                    publishers_table_grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
                   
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

        private void add_reader_Click(object sender, EventArgs e)
        {
            Add_Publisher form_PublisherAdd = new bd_1.Add_Publisher();
            if (form_PublisherAdd.ShowDialog() == DialogResult.OK)
            {
                get_data();
            }
        }

        private void publishers_table_grid_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (toggle_mode.Checked == true)
            {
                string Name_p = publishers_table_grid.SelectedRows[0].Cells[0].Value.ToString();
                string City_p = publishers_table_grid.SelectedRows[0].Cells[1].Value.ToString();
                string Phone = publishers_table_grid.SelectedRows[0].Cells[2].Value.ToString();
                Edit_Publisher edit_p = new Edit_Publisher(Name_p, City_p, Phone);
                if (edit_p.ShowDialog() == DialogResult.OK)
                {
                    get_data();
                }


            }
        }

        private void publishers_table_grid_RowsAdded_1(object sender, DataGridViewRowsAddedEventArgs e)
        {

            for (int i = e.RowIndex; i < e.RowIndex + e.RowCount; i++)
            {
                publishers_table_grid.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }

        private void publishers_table_grid_RowsRemoved_1(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            UpdateRowHeaders();
        }

        private void rapot_publisher_Click(object sender, EventArgs e)
        {
            Publisher_report new_report = new Publisher_report();
            new_report.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Publisher_static new_p = new Publisher_static();
            new_p.Show();
        }

        private void search_TextChanged(object sender, EventArgs e)
        {
            string filter = $"[Phone] LIKE '%{search.Text}%' OR [City] LIKE '%{search.Text}%' OR [Name Publisher] LIKE '%{search.Text}%'";
            (publishers_table_grid.DataSource as DataTable).DefaultView.RowFilter = filter;
        }

        private void toggle_mode_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
