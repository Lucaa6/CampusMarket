using System.Text.Json;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Domain.Reservations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CampusMarket.Infrastructure.Sqlite;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Listing> Listings => Set<Listing>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Money is an immutable record that the domain replaces wholesale in UpdateDetails.
        // A value converter keeps it a plain scalar property, so EF's change detection
        // compares it by record equality and the Listing constructor still binds `askingPrice`.
        var moneyConverter = new ValueConverter<Money, string>(
            money => JsonSerializer.Serialize(money, (JsonSerializerOptions?)null),
            json => JsonSerializer.Deserialize<Money>(json, (JsonSerializerOptions?)null)!);

        modelBuilder.Entity<Listing>(entity =>
        {
            entity.HasKey(l => l.Id);
            entity.Property(l => l.Id).ValueGeneratedNever();
            entity.Property(l => l.Title).IsRequired();
            entity.Property(l => l.Category).IsRequired();
            entity.Property(l => l.Condition).HasConversion<string>();
            entity.Property(l => l.Status).HasConversion<string>();
            entity.Property(l => l.AskingPrice).HasConversion(moneyConverter).IsRequired();
            entity.Property(l => l.Version).IsConcurrencyToken();
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.Property(m => m.Id).ValueGeneratedNever();
            entity.Property(m => m.FirstName).IsRequired();
            entity.Property(m => m.LastName).IsRequired();
            entity.Property(m => m.Email).IsRequired();

            // Reservation.BuyerId is the member that owns the reservation.
            entity.HasMany(m => m.Reservations)
                  .WithOne()
                  .HasForeignKey(r => r.BuyerId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Id).ValueGeneratedNever();
            entity.Property(r => r.Status).HasConversion<string>();

            // ListingId is deliberately a plain column (no FK), matching the
            // in-memory behavior where deleting a listing never touched reservations.
            entity.HasIndex(r => r.ListingId);
        });

        // Join entity shared by Member.FavoriteListings and Listing.FavoritedBy.
        modelBuilder.Entity<FavoriteListing>(entity =>
        {
            entity.HasKey(f => new { f.MemberId, f.ListingId });
            entity.Property(f => f.MemberId).ValueGeneratedNever();
            entity.Property(f => f.ListingId).ValueGeneratedNever();

            entity.HasOne<Member>()
                  .WithMany(m => m.FavoriteListings)
                  .HasForeignKey(f => f.MemberId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<Listing>()
                  .WithMany(l => l.FavoritedBy)
                  .HasForeignKey(f => f.ListingId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
