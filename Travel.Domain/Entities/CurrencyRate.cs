// TravelCompanion.Domain/Entities/CurrencyRate.cs

namespace Travel.Domain.Entities;
public class CurrencyRate
{
    public int Id { get; set; }
    public string FromCurrency { get; set; } = string.Empty;
    public string ToCurrency { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public DateTime LastUpdated { get; set; }
}