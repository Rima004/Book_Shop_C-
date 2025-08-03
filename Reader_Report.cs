using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bd_1
{
    public partial class Reader_Report : Form
    {
        public Reader_Report()
        {
            InitializeComponent();
            
        }

        private void Reader_Report_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "iNDIVIDUAL_3Reader_2.Readers_View". При необходимости она может быть перемещена или удалена.
            this.readers_ViewTableAdapter.Fill(this.iNDIVIDUAL_3Reader_2.Readers_View);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "iNDIVIDUAL_3Reader_1.View_ReaderLoanStats". При необходимости она может быть перемещена или удалена.
            this.view_ReaderLoanStatsTableAdapter.Fill(this.iNDIVIDUAL_3Reader_1.View_ReaderLoanStats);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "iNDIVIDUAL_3Reader_1.View_ReaderLoanStats". При необходимости она может быть перемещена или удалена.

            // TODO: данная строка кода позволяет загрузить данные в таблицу "iNDIVIDUAL_3Reader_view_count.View_ReaderBookCount". При необходимости она может быть перемещена или удалена.



            this.reportViewer2.RefreshReport();
   
            this.reportViewer1.RefreshReport();
        }

        private void readerTableToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void reportViewer2_Load(object sender, EventArgs e)
        {

        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void reportViewer1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
