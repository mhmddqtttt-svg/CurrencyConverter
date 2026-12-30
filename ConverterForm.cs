using System;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class ConverterForm : Form
    {
        public ConverterForm()
        {
            InitializeComponent();
            day = RateArchive.Latest();
            if (day == null)
            {
                lblLatestDate.Text = "استورد الأسعار أولًا.";
                pnlConversion.Enabled = false;
                return;
            }
            lblLatestDate.Text = "أحدث تاريخ للأسعار: " + day.Date.ToString("dd-MM-yyyy");
            foreach (string code in day.Rates.Keys)
            {
                cmbFromCurrency.Items.Add(code);
                cmbToCurrency.Items.Add(code);
            }
            cmbFromCurrency.SelectedItem = "USD";
            cmbToCurrency.SelectedIndex = 0;
            if (cmbToCurrency.Text == "USD") cmbToCurrency.SelectedIndex = 1;
            txtAmount.TextChanged += InputChanged;
            cmbFromCurrency.SelectedIndexChanged += InputChanged;
            cmbToCurrency.SelectedIndexChanged += InputChanged;
            btnSwap.Click += Swap_Click;
            btnConvert.Click += Convert_Click;
            btnAddFavorite.Click += Favorite_Click;
            btnAddFavorite.Text = "☆  إضافة للمفضلة";
            UpdateResult(false);
        }

        private DailyRates day;

        public void SelectPair(CurrencyPair pair)
        {
            cmbFromCurrency.SelectedItem = pair.From;
            cmbToCurrency.SelectedItem = pair.To;
        }

        private void Favorite_Click(object sender, EventArgs e)
        {
            if (CurrencyPair.AddPair(cmbFromCurrency.Text, cmbToCurrency.Text))
                btnAddFavorite.Text = "تمت الإضافة للمفضلة";
            else
                btnAddFavorite.Text = "الزوج موجود في المفضلة";
        }

        private void InputChanged(object sender, EventArgs e)
        {
            btnAddFavorite.Text = "☆  إضافة للمفضلة";
            UpdateResult(false);
        }

        private void Convert_Click(object sender, EventArgs e)
        {
            UpdateResult(true);
        }

        private void Swap_Click(object sender, EventArgs e)
        {
            string oldFrom = cmbFromCurrency.Text;
            cmbFromCurrency.SelectedItem = cmbToCurrency.Text;
            cmbToCurrency.SelectedItem = oldFrom;
        }

        private void UpdateResult(bool showError)
        {
            txtResult.Clear();
            string from = cmbFromCurrency.Text;
            string to = cmbToCurrency.Text;
            lblExchangeRate.Text = "";
            try
            {
                decimal unit = day.ConvertAmount(1m, from, to);
                lblExchangeRate.Text = "1 " + from + " = " + unit.ToString("F6") + " " + to;
                decimal amount;
                if (!decimal.TryParse(txtAmount.Text, System.Globalization.NumberStyles.AllowDecimalPoint,
                    System.Globalization.CultureInfo.CurrentCulture, out amount) || amount < 0)
                {
                    if (showError) MessageBox.Show("أدخل مبلغًا رقميًا غير سالب.");
                    return;
                }
                decimal result = day.ConvertAmount(amount, from, to);
                txtResult.Text = result.ToString("F4") + " " + to;
            }
            catch (OverflowException)
            {
                lblExchangeRate.Text = "القيمة خارج النطاق المسموح.";
            }
        }
    }
}
