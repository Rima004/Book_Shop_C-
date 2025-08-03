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
    public partial class Form_Report : Form
    {
        public Form_Report()
        {
            InitializeComponent();
        }

        private void Form_Report_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "iNDIVIDUAL_3Author_2.View_AuthorInfo". При необходимости она может быть перемещена или удалена.
            this.view_AuthorInfoTableAdapter.Fill(this.iNDIVIDUAL_3Author_2.View_AuthorInfo);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "iNDIVIDUAL_3Author_1.AuthorGenreCount". При необходимости она может быть перемещена или удалена.
            this.authorGenreCountTableAdapter.Fill(this.iNDIVIDUAL_3Author_1.AuthorGenreCount);

            this.reportViewer1.RefreshReport();
            this.reportViewer2.RefreshReport();
        }
    }
}
