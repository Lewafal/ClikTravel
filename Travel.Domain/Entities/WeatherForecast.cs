// TravelCompanion.Domain/Entities/WeatherForecast.cs
namespace Travel.Domain.Entities;
public class WeatherForecast
{
    public int Id { get; set; }
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Condition { get; set; } = string.Empty; // ex: Sunny, Rainy
    public decimal Temperature { get; set; }
    public DateTime Date { get; set; }
}