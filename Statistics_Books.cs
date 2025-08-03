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
    public partial class Statistics_Books : Form
    {
        public Statistics_Books()
        {
            InitializeComponent();
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.ChartAreas.Add(new ChartArea("Number of books by each author"));
            DataTable table_book = books.chart();

            Series new_series = new Series();
            new_series.ChartType = SeriesChartType.Column;
            new_series.IsValueShownAsLabel = true;
            chart1.ChartAreas[0].AxisY.Interval = 1;
            chart1.BackColor = Color.AliceBlue;
            for (int i = 0; i < table_book.Rows.Count; i++)
            {
                new_series.Points.AddXY(table_book.Rows[i][0].ToString(), Convert.ToUInt32(table_book.Rows[i][1]));
            }
            chart1.Series.Add(new_series);
            chart1.Titles.Add("Books Distribution by Genre");
            chart1.Titles[0].Font = new Font("Arial", 14, FontStyle.Bold);
            chart1.ChartAreas[0].AxisX.Interval = 1;
            chart1.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
            chart1.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Arial", 8);


            chart2.Series.Clear();
            chart2.ChartAreas.Clear();
            chart2.ChartAreas.Add(new ChartArea("Books by Year of Publication"));
            DataTable table2 = books.chart2();
            Series series2 = new Series();
            series2.IsValueShownAsLabel = true;
            series2.ChartType = SeriesChartType.Pie;
            for(int i=0; i < table2.Rows.Count; i++)
            {
                series2.Points.AddXY(table2.Rows[i][0], table2.Rows[i][1]);
            }
            chart2.Series.Add(series2);
            chart2.Titles.Add(new Title());
            chart2.Titles[0].Text = "Books by Year of Publication";
            chart2.Titles[0].Font = new Font("Arial", 14, FontStyle.Bold);
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }
    }
}
