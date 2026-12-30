using System;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            btnLogout.Click += Logout_Click;
            string folder = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(MainForm).Assembly.Location), "Data");
            string errors = RateArchive.LoadFolder(folder);
            if (errors != "") MessageBox.Show(errors);
        }

        private void Logout_Click(object sender, EventArgs e)
        {
            CurrencyPair.Favorites.Clear();
            DialogResult = DialogResult.OK;
        }

        public void OpenPair(CurrencyPair pair)
        {
            DailyRates latest = RateArchive.Latest();
            if (latest == null || !latest.Rates.ContainsKey(pair.From) || !latest.Rates.ContainsKey(pair.To))
            {
                MessageBox.Show("الزوج غير متاح في أحدث الأسعار.");
                return;
            }
            btnConverter.PerformClick();
            ConverterForm converter = (ConverterForm)currentPage;
            converter.SelectPair(pair);
        }

        private Form currentPage;

        private void ToggleMenu_Click(object sender, EventArgs e)
        {
            bool compact = pnlSidebar.Width > btnToggleMenu.Width * 2;
            pnlSidebar.Width = btnToggleMenu.Width * (compact ? 72 : 220) / 52;
            lblMenu.Visible = !compact;
            Button[] buttons = { btnHome, btnRates, btnConverter, btnFavorites, btnHistory, btnLogout };
            string[] icons = { "⌂", "$", "⇄", "☆", "∿", "↪" };
            for (int i = 0; i < buttons.Length; i++)
                buttons[i].Text = compact ? icons[i] : buttons[i].AccessibleName;
        }

        private void Navigation_Click(object sender, EventArgs e)
        {
            if (currentPage != null) currentPage.Dispose();
            currentPage = null;
            if (sender == btnRates) currentPage = new RatesForm();
            if (sender == btnConverter) currentPage = new ConverterForm();
            if (sender == btnFavorites) currentPage = new FavoritesForm();
            if (sender == btnHistory) currentPage = new HistoryForm();

            pnlHome.Visible = currentPage == null;
            if (currentPage != null)
            {
                currentPage.TopLevel = false;
                currentPage.Dock = DockStyle.Fill;
                pnlContent.Controls.Add(currentPage);
                currentPage.Show();
            }
            foreach (Button button in new[] { btnHome, btnRates, btnConverter, btnFavorites, btnHistory })
                button.BackColor = sender == button ? System.Drawing.Color.FromArgb(12, 103, 156) : pnlSidebar.BackColor;
        }
    }
}
