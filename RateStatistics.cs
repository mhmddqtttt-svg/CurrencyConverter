namespace CurrencyConverter
{
    public class RateStatistics
    {
        public int Count { get; private set; }
        public decimal Minimum { get; private set; }
        public decimal Maximum { get; private set; }
        public decimal Average { get; private set; }

        public void Add(decimal price)
        {
            if (Count == 0 || price < Minimum) Minimum = price;
            if (Count == 0 || price > Maximum) Maximum = price;
            Count++;
            // تحديث المتوسط دون جمع أسعار كبيرة قد تتجاوز سعة decimal
            Average = Average + (price - Average) / Count;
        }
    }
}
