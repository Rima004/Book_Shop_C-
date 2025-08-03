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
    public partial class Loans : Form
    {
        private string role;
        public Loans(string r)
        {
            InitializeComponent();
            role = r;
            view.Columns.Clear();
            view.MultiSelect = false;
            Books_Loans.get_data();
            view.DataSource = Books_Loans.table_loans.Tables[0];
            view.Columns["Id"].Visible = false;
            view.Columns["Reader_id"].Visible = false;
            view.Columns["Book_id"].Visible = false;
            switch (role)
            {

                case "admin":
                    break;
                case "accountant":
                    Add.Enabled = false;
                    toggle_mode.Hide();

                    break;
                case "librarian":

                    break;
            }

        }


        private void get_data()
        {
            try
            {
                view.DataSource = null;
                view.Rows.Clear();
                view.Columns.Clear();

                Books_Loans.get_data();

                if (Books_Loans.table_loans.Tables.Count > 0)
                {
                    view.DataSource = Books_Loans.table_loans.Tables[0];

                    view.Columns["Id"].Visible = false;
                    view.Columns["Reader_id"].Visible = false;
                    view.Columns["Book_id"].Visible = false;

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

        private void Add_Click(object sender, EventArgs e)
        {
            Add_loans add_l = new Add_loans();
            DialogResult result = add_l.ShowDialog();
            if (result == DialogResult.OK) { 
                get_data();
            
            }
        }

        private void view_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            for (int i = e.RowIndex; i < e.RowIndex + e.RowCount; i++)
            {
           
                view.Rows[i].HeaderCell.Value = (i + 1).ToString();

               
                var cell = view.Rows[i].Cells[6];
                string status = cell.Value?.ToString();

                if (status == "Borrowed")
                {
                    cell.Style.ForeColor = Color.Red;
                }
                else if (status == "Returned")
                {
                    cell.Style.ForeColor = Color.Green;
                }
            }
        }


        private void UpdateRowHeaders()
        {
            for (int i = 0; i < view.Rows.Count; i++)
            {

                view.Rows[i].HeaderCell.Value = (i + 1).ToString();


                var cell = view.Rows[i].Cells[6];
                string status = cell.Value?.ToString();

                if (status == "Borrowed")
                {
                    cell.Style.ForeColor = Color.Red;
                }
                else if (status == "Returned")
                {
                    cell.Style.ForeColor = Color.Green;
                }
            }
        }

        private void view_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            UpdateRowHeaders();
        }

        private void view_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (toggle_mode.Checked) {

              int id = Convert.ToInt32( view.SelectedRows[0].Cells[0].Value);
              int id_reader = Convert.ToInt32(view.SelectedRows[0].Cells[2].Value);
              int id_book = Convert.ToInt32(view.SelectedRows[0].Cells[3].Value);
              string status = view.SelectedRows[0].Cells[6].Value.ToString();






                Edit_loans edit_loan = new Edit_loans(id, id_reader, id_book,(DateTime)view.SelectedRows[0].Cells[5].Value,status);
                DialogResult result = edit_loan.ShowDialog();

                if (result == DialogResult.OK) {

                    get_data();
                }
        

            }
}

        private void search_TextChanged(object sender, EventArgs e)
        {

            string filter = $"[Reader full name] LIKE '%{search.Text}%' OR [Title] LIKE '%{search.Text}%' OR [Status] LIKE '%{search.Text}%'";
            (view.DataSource as DataTable).DefaultView.RowFilter = filter;
        }

        private void statistics_Click(object sender, EventArgs e)
        {
            Statistics_loan static_1 = new Statistics_loan();
            static_1.ShowDialog();
        }

        private void Report_button_Click(object sender, EventArgs e)
        {
            Report_loans loans = new Report_loans();
            loans.Show();
        }
    }
}
