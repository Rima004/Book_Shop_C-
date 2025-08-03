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
    public partial class Publisher_static : Form
    {
        public Publisher_static()
        {
            InitializeComponent();
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.ChartAreas.Add("Number of Books by Publisher");

            Series series1 = new Series();
            series1.ChartType = SeriesChartType.Column;

            DataTable dt_1 = Publishers.chart1();

            chart1.ChartAreas[0].AxisX.Interval = 1;
            chart1.ChartAreas[0].AxisY.Interval = 1;

    
            chart1.Titles.Clear(); 
            Title title = new Title();
            title.Text = "Number of Books by Publisher";
            title.Font = new Font("Arial", 12, FontStyle.Bold);
            title.ForeColor = Color.Black;
            title.Alignment = ContentAlignment.TopCenter;
            title.Docking = Docking.Top;
            title.DockedToChartArea = "Number of Books by Publisher";
            chart1.Titles.Add(title);

            for (int i = 0; i < dt_1.Rows.Count; i++)
            {
                series1.Points.AddXY(dt_1.Rows[i][0], dt_1.Rows[i][1]);
            }

            chart1.Series.Add(series1);

            //CHART2
            chart2.Series.Clear();
            chart2.ChartAreas.Clear();
            chart2.ChartAreas.Add("MainArea");

            Series series2 = new Series();
            series2.ChartType = SeriesChartType.Pie;

            DataTable dt_2 = Publishers.chart2();
            for (int i = 0; i < dt_2.Rows.Count; i++)
            {
                series2.Points.AddXY(dt_2.Rows[i][1], dt_2.Rows[i][2]);
            }

            // Заголовок
            Title title2 = new Title();
            title2.Text = "Publishers with the total price of all their books";
            title2.Font = new Font("Arial", 12, FontStyle.Bold);
            title2.ForeColor = Color.Black;
            title2.Alignment = ContentAlignment.TopCenter;
            title2.Docking = Docking.Top;
                                          
            chart2.Titles.Add(title2);

            // Подписи значений на круге
            series2.Label = "#VAL";

            // Добавляем серию
            chart2.Series.Add(series2);


        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }
    }
}
