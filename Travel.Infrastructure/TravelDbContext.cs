using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Travel.Domain.Entities;

namespace Travel.Infrastructure;

public class TravelDbContext : IdentityDbContext<IdentityUser>
{
    public TravelDbContext(DbContextOptions<TravelDbContext> options)
        : base(options) { }
            // Chaque DbSet correspond à une table
    public DbSet<Flight> Flights { get; set; }
    public DbSet<Hotel> Hotels { get; set; }
    public DbSet<WeatherForecast> WeatherForecasts { get; set; }
    public DbSet<CurrencyRate> CurrencyRates { get; set; }
    public DbSet<Favorite> Favorites { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Exemple : relation entre Favorite et Flight/Hotel
        builder.Entity<Favorite>()
            .HasOne<Flight>()
            .WithMany()
            .HasForeignKey(f => f.FlightId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Favorite>()
            .HasOne<Hotel>()
            .WithMany()
            .HasForeignKey(f => f.HotelId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    // Tu peux ajouter plus tard d’autres DbSet<> pour Flights, Hotels, etc.
}
    // public DbSet<Flight> Flights { get; set; }
    // public DbSet<Hotel> Hotels { get; set; }