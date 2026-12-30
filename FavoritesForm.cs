using System;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class FavoritesForm : Form
    {
        public FavoritesForm()
        {
            InitializeComponent();
            btnUsePair.Click += Use_Click;
            btnDeleteSelected.Click += Delete_Click;
            dgvFavorites.CellDoubleClick += RowDoubleClick;
            ShowPairs();
        }

        private void ShowPairs()
        {
            dgvFavorites.Rows.Clear();
            foreach (CurrencyPair pair in CurrencyPair.Favorites)
                dgvFavorites.Rows.Add(pair.From, pair.To);
        }

        private void Use_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow == null) return;
            int index = dgvFavorites.CurrentRow.Index;
            MainForm main = (MainForm)ParentForm;
            main.OpenPair(CurrencyPair.Favorites[index]);
        }

        private void RowDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) Use_Click(sender, e);
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow == null) return;
            CurrencyPair.Favorites.RemoveAt(dgvFavorites.CurrentRow.Index);
            ShowPairs();
        }
    }
}
