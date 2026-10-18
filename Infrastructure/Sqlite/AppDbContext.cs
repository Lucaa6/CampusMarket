using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Domain.Reservations;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Infrastructure.Sqlite;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Listing> Listings => Set<Listing>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(b =>
        {
            b.ToTable("Members");
            b.HasKey(m => m.Id);
            b.Property(m => m.Id).ValueGeneratedNever();
            b.Property(m => m.FirstName).IsRequired().HasMaxLength(100);
            b.Property(m => m.LastName).IsRequired().HasMaxLength(100);
            b.Property(m => m.Email).IsRequired().HasMaxLength(256);
            b.HasIndex(m => m.Email).IsUnique();

            // Optimistic concurrency: the domain increments Version, EF puts it in the UPDATE's WHERE.
            b.Property(m => m.Version).IsConcurrencyToken();

            b.HasMany(m => m.Reservations)
                .WithOne()
                .HasForeignKey(r => r.BuyerId)
                .OnDelete(DeleteBehavior.Cascade);
            b.Navigation(m => m.Reservations).UsePropertyAccessMode(PropertyAccessMode.Field);

            // Favorites are not part of the 3-table schema yet.
            b.Ignore(m => m.FavoriteListings);
        });

        modelBuilder.Entity<Listing>(b =>
        {
            b.ToTable("Listings");
            b.HasKey(l => l.Id);
            b.Property(l => l.Id).ValueGeneratedNever();
            b.Property(l => l.Title).IsRequired().HasMaxLength(200);
            b.Property(l => l.Category).IsRequired().HasMaxLength(100);
            b.Property(l => l.Condition).HasConversion<string>().HasMaxLength(20);
            b.Property(l => l.Status).HasConversion<string>().HasMaxLength(20);
            b.Property(l => l.Version).IsConcurrencyToken();

            b.OwnsOne(l => l.AskingPrice, money =>
            {
                money.Property(x => x.Amount).HasColumnName("AskingPrice");
                money.Property(x => x.Currency).HasColumnName("Currency").HasMaxLength(3);
            });
            b.Navigation(l => l.AskingPrice).IsRequired();

            b.HasOne<Member>()
                .WithMany()
                .HasForeignKey(l => l.SellerId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(l => l.Status);
            b.HasIndex(l => l.Category);

            b.Ignore(l => l.FavoritedBy);
        });

        modelBuilder.Entity<Reservation>(b =>
        {
            b.ToTable("Reservations");
            b.HasKey(r => r.Id);
            b.Property(r => r.Id).ValueGeneratedNever();
            b.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);

            b.HasOne<Listing>()
                .WithMany()
                .HasForeignKey(r => r.ListingId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(r => r.ListingId);
        });
    }
}
