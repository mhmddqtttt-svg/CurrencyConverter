using System;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class RatesForm : Form
    {
        public RatesForm()
        {
            InitializeComponent();
            cmbRateDate.SelectedIndexChanged += DateChanged;
            btnImport.Click += Import_Click;
            FillDates();
        }

        private void FillDates()
        {
            cmbRateDate.Items.Clear();
            foreach (DateTime date in RateArchive.Days.Keys)
                cmbRateDate.Items.Add(date);

            if (cmbRateDate.Items.Count > 0)
                cmbRateDate.SelectedIndex = cmbRateDate.Items.Count - 1;
            else
                lblCurrencyCount.Text = "لا توجد أسعار. استورد ملفًا.";
        }

        private void DateChanged(object sender, EventArgs e)
        {
            dgvRates.Rows.Clear();
            if (cmbRateDate.SelectedItem == null) return;
            DateTime date = (DateTime)cmbRateDate.SelectedItem;
            DailyRates day = RateArchive.Days[date];
            foreach (string code in day.Rates.Keys)
                dgvRates.Rows.Add(code, RateArchive.CurrencyName(code), day.Rates[code]);

            lblCurrencyCount.Text = "عدد العملات: " + day.Rates.Count;
            lblDataDate.Text = "تاريخ البيانات: " + date.ToString("dd-MM-yyyy");
        }

        private void Import_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "JSON (*.json)|*.json";
                dialog.Multiselect = true;
                if (dialog.ShowDialog() != DialogResult.OK) return;
                string errors = RateArchive.Import(dialog.FileNames);
                FillDates();
                if (errors != "") MessageBox.Show("تعذر استيراد الملفات التالية:\n" + errors);
                else MessageBox.Show("تم تحديث الأسعار.");
            }
        }
    }
}
