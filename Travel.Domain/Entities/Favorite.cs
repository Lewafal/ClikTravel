// TravelCompanion.Domain/Entities/Favorite.cs
namespace Travel.Domain.Entities;
public class Favorite
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty; // FK vers IdentityUser.Id
    public int? FlightId { get; set; }
    public int? HotelId { get; set; }
}