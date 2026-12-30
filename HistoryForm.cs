using System;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
namespace CurrencyConverter
{
    public partial class HistoryForm : Form
    {
        public HistoryForm()
        {
            InitializeComponent();
            btnShowChart.Click += ShowChart_Click;
            if (RateArchive.Days.Count == 0)
            {
                lblChartHint.Text = "استورد الأسعار أولًا.";
                btnShowChart.Enabled = false;
                return;
            }
            dtpFrom.Value = RateArchive.Days.Keys[0];
            dtpTo.Value = RateArchive.Latest().Date;
            foreach (DailyRates day in RateArchive.Days.Values)
            {
                foreach (string code in day.Rates.Keys)
                {
                    if (code != "USD" && !cmbCurrency.Items.Contains(code))
                        cmbCurrency.Items.Add(code);
                }
            }
            cmbCurrency.SelectedIndex = 0;
            CreateChart();
        }

        private Chart chart;
        private Series line;

        private void CreateChart()
        {
            chart = new Chart();
            chart.Dock = DockStyle.Fill;
            chart.RightToLeft = RightToLeft.No;
            ChartArea area = new ChartArea();
            area.AxisX.LabelStyle.Format = "dd-MM";
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.IsStartedFromZero = false;
            area.AxisY.MajorGrid.LineColor = System.Drawing.Color.AliceBlue;
            chart.ChartAreas.Add(area);
            line = new Series("Rates");
            line.ChartType = SeriesChartType.Line;
            line.XValueType = ChartValueType.DateTime;
            line.MarkerStyle = MarkerStyle.Circle;
            line.MarkerSize = 8;
            line.BorderWidth = 3;
            line.Color = System.Drawing.Color.Teal;
            chart.Series.Add(line);
            chart.Visible = false;
            pnlChart.Controls.Add(chart);
        }

        private void ShowChart_Click(object sender, EventArgs e)
        {
            line.Points.Clear();
            chart.Visible = false;
            lblChartHint.Visible = true;
            lblDays.Text = lblMinRate.Text = lblMaxRate.Text = lblAverageRate.Text = "—";
            DateTime start = dtpFrom.Value.Date;
            DateTime end = dtpTo.Value.Date;
            if (start > end)
            {
                lblChartHint.Text = "تاريخ البداية يجب ألا يتجاوز تاريخ النهاية.";
                return;
            }

            string code = cmbCurrency.Text;
            RateStatistics stats = new RateStatistics();
            foreach (DailyRates day in RateArchive.Days.Values)
            {
                if (day.Date >= start && day.Date <= end && day.Rates.ContainsKey(code))
                {
                    decimal price = day.Rates[code];
                    stats.Add(price);
                    line.Points.AddXY(day.Date, (double)price);
                }
            }
            if (stats.Count == 0)
            {
                lblChartHint.Text = "لا توجد بيانات لهذه العملة خلال الفترة المختارة.";
                return;
            }
            lblDays.Text = stats.Count.ToString();
            lblMinRate.Text = stats.Minimum.ToString("F4");
            lblMaxRate.Text = stats.Maximum.ToString("F4");
            lblAverageRate.Text = stats.Average.ToString("F4");
            chart.ChartAreas[0].AxisY.Title = code + " / USD";
            lblChartHint.Visible = false;
            chart.Visible = true;
        }
    }
}
