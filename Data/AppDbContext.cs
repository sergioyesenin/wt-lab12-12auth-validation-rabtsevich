using Microsoft.EntityFrameworkCore;
using wt_lab12_12auth_validation_rabtsevich.Models;

namespace wt_lab12_12auth_validation_rabtsevich.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Airline> Airlines => Set<Airline>();
    public DbSet<Aircraft> Aircrafts => Set<Aircraft>();
    public DbSet<Flight> Flights => Set<Flight>();

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var user = modelBuilder.Entity<User>();
        user.HasIndex(u => u.Login).IsUnique();
        user.Property(u => u.PasswordHash).HasColumnName("Password");

        var airline = modelBuilder.Entity<Airline>();
        airline.ToTable("Airlines");
        airline.Property(a => a.Id).HasIdentityOptions(startValue: 100);
        airline.Property<string?>("LogoUrl");
        airline.HasIndex(a => a.IataCode).IsUnique();

        var aircraft = modelBuilder.Entity<Aircraft>();
        aircraft.ToTable("Aircrafts");
        aircraft.Property(a => a.Id).HasIdentityOptions(startValue: 100);
        aircraft.HasIndex(a => a.TailNumber).IsUnique();
        aircraft.HasOne(a => a.Airline)
            .WithMany()
            .HasForeignKey(a => a.AirlineId)
            .OnDelete(DeleteBehavior.Restrict);

        var flight = modelBuilder.Entity<Flight>();
        flight.ToTable("Flights");
        flight.HasIndex(f => f.FlightNumber).IsUnique();

        flight.Property(f => f.Id).HasIdentityOptions(startValue: 100);
        flight.Property(f => f.DepartureTime)
            .HasColumnType("timestamp without time zone")
            .HasConversion(
                value => DateTime.SpecifyKind(value, DateTimeKind.Unspecified),
                value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

        flight.HasOne(f => f.Airline)
            .WithMany()
            .HasForeignKey(f => f.AirlineId)
            .OnDelete(DeleteBehavior.Restrict);

        flight.HasOne(f => f.Aircraft)
            .WithMany()
            .HasForeignKey(f => f.AircraftId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}