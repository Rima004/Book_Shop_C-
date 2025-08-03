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
    public partial class Reports : Form
    {
        public Reports()
        {
            InitializeComponent();
        }

        private void Reports_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "iNDIVIDUAL_3DataSet6.View_AvgPriceByGenre". При необходимости она может быть перемещена или удалена.
            this.view_AvgPriceByGenreTableAdapter.Fill(this.iNDIVIDUAL_3DataSet6.View_AvgPriceByGenre);

            this.reportViewer1.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
