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
    public partial class Publisher_report : Form
    {
        public Publisher_report()
        {
            InitializeComponent();
        }

        private void Publisher_report_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "iNDIVIDUAL_3Publishers_2.View_BookCountByPublisher". При необходимости она может быть перемещена или удалена.
            this.view_BookCountByPublisherTableAdapter.Fill(this.iNDIVIDUAL_3Publishers_2.View_BookCountByPublisher);

            // TODO: данная строка кода позволяет загрузить данные в таблицу "iNDIVIDUAL_3DataSet_Publisher_count.View_PublisherBookCount". При необходимости она может быть перемещена или удалена.
            // TODO: данная строка кода позволяет загрузить данные в таблицу "iNDIVIDUAL_3DataSet3.View_PublisherBookCount". При необходимости она может быть перемещена или удалена.

            // TODO: данная строка кода позволяет загрузить данные в таблицу "iNDIVIDUAL_3DataSet1.View_table_Publishers". При необходимости она может быть перемещена или удалена.
            this.view_table_PublishersTableAdapter.Fill(this.iNDIVIDUAL_3DataSet1.View_table_Publishers);

            this.reportViewer1.RefreshReport();




            this.reportViewer2.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void reportViewer2_Load(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void reportViewer2_Load_1(object sender, EventArgs e)
        {

        }

        private void reportViewer2_Load_2(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
         
        }
    }
}
