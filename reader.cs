using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bd_1
{
    public partial class reader : Form
    {
        public reader(string role)
        {
            InitializeComponent();
            readers_grid.RowHeadersVisible = true;
           
            readers_grid.Columns.Clear();
            Readers.Get_readers();
            readers_grid.DataSource = Readers.readers_set.Tables[0];
            
            readers_grid.MultiSelect = false;
            Fill_Combobox();
            readers_grid.MultiSelect = false;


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

        }

      
        

        private void UpdateRowHeaders()
        {
            for (int i = 0; i < readers_grid.Rows.Count; i++)
            {
                readers_grid.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }

     
       

        private void get_data()
        {
            try
            {
                readers_grid.DataSource = null;
                readers_grid.Rows.Clear();
                readers_grid.Columns.Clear();

                Readers.Get_readers();

                if (Readers.readers_set.Tables.Count > 0)
                {
                    readers_grid.DataSource = Readers.readers_set.Tables[0];
                    readers_grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
                    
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


        private void button1_Click(object sender, EventArgs e)
        {
            Form_AddReader new_reader = new Form_AddReader();

            if (new_reader.ShowDialog() == DialogResult.OK)
            {
                get_data();
            }
        }

        private void readers_grid_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
             if(toggle_mode.Checked == true)
            {
                

                string LastName = readers_grid.SelectedRows[0].Cells[0].Value.ToString();
                string FirstName = readers_grid.SelectedRows[0].Cells[1].Value.ToString();
                string Patronymic = readers_grid.SelectedRows[0].Cells[2].Value.ToString();
                string Class = readers_grid.SelectedRows[0].Cells[3].Value.ToString();
                DateTimePicker birthDate = new DateTimePicker();
                birthDate.Value = Convert.ToDateTime(readers_grid.SelectedRows[0].Cells[4].Value);
                string Street = readers_grid.SelectedRows[0].Cells[5].Value.ToString();
                string House = readers_grid.SelectedRows[0].Cells[6].Value.ToString();
                string Apartment = readers_grid.SelectedRows[0].Cells[7].Value.ToString();
                string Phone = readers_grid.SelectedRows[0].Cells[8].Value.ToString();

                Edit_reader edit_Reader = new Edit_reader(LastName,FirstName,Patronymic,Class,birthDate,Street,House,Apartment,Phone);
                
                if (edit_Reader.ShowDialog() == DialogResult.OK)
                {
                    get_data();
                }
            }
        }

        private void readers_grid_RowsAdded_1(object sender, DataGridViewRowsAddedEventArgs e)
        {

            for (int i = e.RowIndex; i < e.RowIndex + e.RowCount; i++)
            {
                readers_grid.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }

        private void readers_grid_RowsRemoved_1(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            UpdateRowHeaders();
        }

        private void Fill_Combobox()
        {
            int now_date = DateTime.Now.Year;
        
            int min_date = now_date - 19;
            int max_date = now_date - 5;

            for (int i = min_date; i <= max_date; i++)
            {
                guna2ComboBox1.Items.Add(i.ToString());
            }

            
            guna2ComboBox1.Items.Add("All");
        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
{
            if (guna2ComboBox1.SelectedItem != null)
            {
                if (guna2ComboBox1.SelectedItem.ToString() == "Все")
                {
                    (readers_grid.DataSource as DataTable).DefaultView.RowFilter = "";
                    return;
                }

                int selectedYear = Convert.ToInt32(guna2ComboBox1.SelectedItem);

                DateTime startDate = new DateTime(selectedYear, 1, 1);
                DateTime endDate = startDate.AddYears(1);

                string filter = $"Birth >= #{startDate:MM/dd/yyyy}# AND Birth< #{endDate:MM/dd/yyyy}#";

                (readers_grid.DataSource as DataTable).DefaultView.RowFilter = filter;
            }
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            Statistics_Reader statistics1 = new Statistics_Reader();
            statistics1.Show();
        }

        private void reader_Load(object sender, EventArgs e)
        {

            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Reader_Report new_rpot = new Reader_Report();
            new_rpot.Show();
        }

        private void toggle_mode_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void search_TextChanged(object sender, EventArgs e)
        {
            string filter = $"[Last Name] LIKE '%{search.Text}%' OR [First Name] LIKE '%{search.Text}%' OR [Patronymic] LIKE '%{search.Text}%' OR [Class] LIKE '%{search.Text}%'  OR [Street] LIKE '%{search.Text}%'";
            (readers_grid.DataSource as DataTable).DefaultView.RowFilter = filter;

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void readers_grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
