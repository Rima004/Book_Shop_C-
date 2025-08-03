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
    public partial class Statistics_loan : Form
    {
        public Statistics_loan()
        {
            InitializeComponent();
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.ChartAreas.Add("Return status");

            Series series1 = new Series();
            series1.ChartType = SeriesChartType.Pie;

            DataTable dt_1 = Books_Loans.chart();

            chart1.Titles.Clear();
            Title title = new Title();
            title.Text = "Return status";
            title.Font = new Font("Sim-sun", 22, FontStyle.Bold);
            title.ForeColor = Color.DarkSlateGray;
            title.Alignment = ContentAlignment.TopLeft;
            title.Docking = Docking.Top;
            title.DockedToChartArea = "Return status";
            chart1.Titles.Add(title);

            for (int i = 0; i < dt_1.Rows.Count; i++)
            {
                series1.Points.AddXY(dt_1.Rows[i][0], dt_1.Rows[i][1]);
            }

            series1.Label = "#PERCENT";
            series1.LegendText = "#VALX";
            series1.IsValueShownAsLabel = true;

            chart1.Series.Add(series1);
        }

      
    }
}
