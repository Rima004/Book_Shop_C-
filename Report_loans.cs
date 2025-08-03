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
    public partial class Report_loans : Form
    {
        public Report_loans()
        {
            InitializeComponent();
        }

        private void Report_loans_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "iNDIVIDUAL_3Loans_r_2.View_OrderItems_Details_En". При необходимости она может быть перемещена или удалена.
            this.view_OrderItems_Details_EnTableAdapter.Fill(this.iNDIVIDUAL_3Loans_r_2.View_OrderItems_Details_En);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "iNDIVIDUAL_3Loan_1.View_BookLoanStats". При необходимости она может быть перемещена или удалена.
            this.view_BookLoanStatsTableAdapter.Fill(this.iNDIVIDUAL_3Loan_1.View_BookLoanStats);

            this.reportViewer1.RefreshReport();
            this.reportViewer1.RefreshReport();
            this.reportViewer2.RefreshReport();
        }
    }
}
