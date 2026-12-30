namespace CurrencyConverter
{
    public interface IRateReader
    {
        DailyRates ReadDay(string file);
    }
}
