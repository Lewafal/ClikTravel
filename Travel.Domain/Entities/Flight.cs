// TravelCompanion.Domain/Entities/Flight.cs
namespace Travel.Domain.Entities;
public class Flight
{
    public int Id { get; set; }
    public string Airline { get; set; } = string.Empty;
    public string From { get; set; } = string.Empty;
    public string To { get; set; } = string.Empty;
    public DateTime Departure { get; set; }
    public DateTime Arrival { get; set; }
    public decimal Price { get; set; }
}
