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
    public partial class Statistics_Reader : Form
    {
        public Statistics_Reader()
        {
            InitializeComponent();

            SetupChart();
            FillChartData();
        }

        private void SetupChart()
        {
            chart1.Titles.Clear();
            var title = chart1.Titles.Add("Statistics by Number of Students");
            title.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            title.ForeColor = Color.DarkBlue;

            chart1.Series.Clear();
            chart1.Legends.Clear();

            chart1.ChartAreas[0].AxisX.Title = "Year of Birth";
            chart1.ChartAreas[0].AxisX.TitleFont = new Font("Segoe UI", 12, FontStyle.Bold);
            chart1.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Segoe UI", 10);

            chart1.ChartAreas[0].AxisY.Title = "Number of Students";
            chart1.ChartAreas[0].AxisY.TitleFont = new Font("Segoe UI", 12, FontStyle.Bold);
            chart1.ChartAreas[0].AxisY.LabelStyle.Font = new Font("Segoe UI", 10);

            chart1.ChartAreas[0].AxisX.Interval = 1;
            chart1.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.LightGray;
            chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;
        }

        private void FillChartData()
        {
            int now_year = DateTime.Now.Year;
            int min_year = now_year - 19;
            int max_year = now_year - 5;

            Series series = chart1.Series.Add("Students by Birth Year");
            series.ChartType = SeriesChartType.Column;
            series.Color = Color.DeepSkyBlue;
            series.IsValueShownAsLabel = true;
            series.LabelForeColor = Color.Black;
            series.Font = new Font("Segoe UI", 9, FontStyle.Bold); // Label font above columns

            for (int year = min_year; year <= max_year; year++)
            {
                int count = Readers.number_readers(year);
                series.Points.AddXY(year.ToString(), count);
            }

            AnimateChart(series);
        }

        private void AnimateChart(Series series)
        {
            foreach (DataPoint point in series.Points)
            {
                double value = point.YValues[0];
                if (value == series.Points.Max(p => p.YValues[0]))
                    point.Color = Color.Green; // максимальное значение — зелёный
                else if (value == series.Points.Min(p => p.YValues[0]))
                    point.Color = Color.Red; // минимальное значение — красный
                else
                    point.Color = Color.DeepSkyBlue;
            }

            chart1.Series[0]["PixelPointWidth"] = "40";
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }
    }
}
