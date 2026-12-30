using System;
using System.Collections.Generic;
using System.IO;

namespace CurrencyConverter
{
    public class DailyRates
    {
        public DateTime Date { get; set; }
        public Dictionary<string, decimal> Rates { get; set; }
        public DailyRates() { Rates = new Dictionary<string, decimal>(); }
        public decimal ConvertAmount(decimal amount, string from, string to) { return amount * (Rates[to] / Rates[from]); }
    }

    public static class RateArchive
    {
        public static SortedList<DateTime, DailyRates> Days = new SortedList<DateTime, DailyRates>();
        private static IRateReader reader = new JsonRateReader();
        public static DailyRates Latest() { if (Days.Count == 0) return null; return Days.Values[Days.Count - 1]; }
        public static string LoadFolder(string folder) { Days.Clear(); if (!Directory.Exists(folder)) return "مجلد البيانات غير موجود."; return Import(Directory.GetFiles(folder, "*.json")); }
        public static string Import(string[] files)
        {
            string errors = "";
            foreach (string file in files)
            {
                try { DailyRates day = reader.ReadDay(file); Days[day.Date] = day; }
                catch (Exception ex) { errors += Path.GetFileName(file) + " — " + ex.Message + Environment.NewLine; }
            }
            return errors;
        }
        public static DailyRates ReadDay(string file) { return reader.ReadDay(file); }
        public static string CurrencyName(string code)
        {
            switch (code)
            {
                case "USD": return "دولار أمريكي"; case "ILS": return "شيكل"; case "JOD": return "دينار أردني";
                case "EGP": return "جنيه مصري"; case "SAR": return "ريال سعودي"; case "AED": return "درهم إماراتي";
                case "KWD": return "دينار كويتي"; case "QAR": return "ريال قطري"; case "BHD": return "دينار بحريني";
                case "OMR": return "ريال عُماني"; case "TRY": return "ليرة تركية"; default: return code;
            }
        }
    }
}
