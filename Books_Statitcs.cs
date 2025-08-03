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
    public partial class Books_Statitcs : Form
    {
        public Books_Statitcs()
        {
            InitializeComponent();
        }

        private void Books_Statitcs_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "iNDIVIDUAL_3DataSet7.View_Books_Details". При необходимости она может быть перемещена или удалена.
            this.view_Books_DetailsTableAdapter.Fill(this.iNDIVIDUAL_3DataSet7.View_Books_Details);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "iNDIVIDUAL_3DataSet5.View_Books_Details". При необходимости она может быть перемещена или удалена.

            // TODO: данная строка кода позволяет загрузить данные в таблицу "iNDIVIDUAL_3_Books_1.View_MostBorrowedBooks". При необходимости она может быть перемещена или удалена.



            this.reportViewer2.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
