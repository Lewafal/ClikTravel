// TravelCompanion.Domain/Entities/Hotel.cs
namespace Travel.Domain.Entities;
public class Hotel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
}
