using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace bd_1
{
    public partial class Statistics_Author : Form
    {
        public Statistics_Author()
        {
            InitializeComponent();

            chart1.Series.Clear();
            chart1.ChartAreas.Clear();

            // Добавляем ChartArea с ИМЕНЕМ
            chart1.ChartAreas.Add("Total number of books by each author");

            Series series_1 = new Series("Authors");
            series_1.ChartType = SeriesChartType.Column;

            DataTable table_1 = class_author.chart1();

            chart1.ChartAreas[0].AxisX.Interval = 1;
            chart1.ChartAreas[0].AxisY.Interval = 1;

            for (int i = 0; i < table_1.Rows.Count; i++)
            {
                series_1.Points.AddXY(table_1.Rows[i][0], table_1.Rows[i][1]);
            }

            chart1.Series.Add(series_1);

            Title title_1 = new Title();
            title_1.Text = "Total number of books by each author";
            title_1.Font = new Font("Arial", 12, FontStyle.Bold);
            title_1.ForeColor = Color.Black;
            title_1.Alignment = ContentAlignment.TopCenter;
            title_1.Docking = Docking.Top;
            title_1.IsDockedInsideChartArea = false;
            // Указываем корректное имя ChartArea
            title_1.DockedToChartArea = "Total number of books by each author";

            chart1.Titles.Add(title_1);


        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
    }
}
