namespace CurrencyConverter
{
    public abstract class RateReaderBase : IRateReader
    {
        public abstract DailyRates ReadDay(string file);
    }
}
