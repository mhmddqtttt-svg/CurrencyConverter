using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;

namespace CurrencyConverter
{
    public class JsonRateReader : RateReaderBase
    {
        public override DailyRates ReadDay(string file)
        {
            string text = File.ReadAllText(file);
            JavaScriptSerializer reader = new JavaScriptSerializer();
            Dictionary<string, object> data = reader.Deserialize<Dictionary<string, object>>(text);
            if (data == null || !data.ContainsKey("date") || !data.ContainsKey("base") || !data.ContainsKey("rates"))
                throw new InvalidDataException("الملف لا يحتوي على الحقول المطلوبة.");
            DateTime date;
            if (!DateTime.TryParseExact(data["date"] as string, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                throw new InvalidDataException("تاريخ غير صالح.");
            if (data["base"] as string != "USD")
                throw new InvalidDataException("العملة الأساسية يجب أن تكون USD.");
            Dictionary<string, object> values = data["rates"] as Dictionary<string, object>;
            if (values == null || values.Count < 2)
                throw new InvalidDataException("يلزم وجود عملتين على الأقل.");
            DailyRates day = new DailyRates();
            day.Date = date;
            foreach (string code in values.Keys)
            {
                if (code.Length != 3) throw new InvalidDataException("رمز عملة غير صالح.");
                foreach (char letter in code)
                    if (letter < 'A' || letter > 'Z') throw new InvalidDataException("رمز عملة غير صالح.");
                object value = values[code];
                if (!(value is decimal || value is int || value is long || value is double))
                    throw new InvalidDataException("السعر يجب أن يكون رقمًا.");
                decimal rate = Convert.ToDecimal(value);
                if (rate <= 0) throw new InvalidDataException("السعر يجب أن يكون موجبًا.");
                day.Rates.Add(code, rate);
            }
            if (!day.Rates.ContainsKey("USD") || day.Rates["USD"] != 1)
                throw new InvalidDataException("سعر الدولار يجب أن يساوي واحدًا.");
            return day;
        }
    }
}
