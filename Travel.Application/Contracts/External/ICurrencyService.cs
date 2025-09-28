namespace Travel.Application.Contracts.External
{
    public interface ICurrencyService
    {
        Task<CurrencyResult> ConvertAsync(string fromCurrency, string toCurrency, decimal amount);
    }

    public class CurrencyResult
    {
        public string FromCurrency { get; set; } = string.Empty;
        public string ToCurrency { get; set; } = string.Empty;
        public decimal Rate { get; set; }
        public decimal ConvertedAmount { get; set; }
    }
}
