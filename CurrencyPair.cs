using System.Collections.Generic;

namespace CurrencyConverter
{
    public class CurrencyPair
    {
        public string From { get; set; }
        public string To { get; set; }
        public static List<CurrencyPair> Favorites = new List<CurrencyPair>();

        public static bool AddPair(string from, string to)
        {
            foreach (CurrencyPair pair in Favorites)
            {
                if (pair.From == from && pair.To == to) return false;
            }

            CurrencyPair item = new CurrencyPair();
            item.From = from;
            item.To = to;
            Favorites.Add(item);
            return true;
        }
    }
}
