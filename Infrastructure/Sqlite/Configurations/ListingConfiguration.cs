using System.Text.Json;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members; // Am adăugat acest using pentru a recunoaște clasa Member
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CampusMarket.Infrastructure.Sqlite.Configurations;

public sealed class ListingConfiguration : IEntityTypeConfiguration<Listing>
{
    // Money is an immutable record that the domain replaces wholesale in UpdateDetails.
    // A value converter keeps it a plain scalar property, so EF's change detection
    // compares it by record equality and the Listing constructor still binds `askingPrice`.
    private static readonly ValueConverter<Money, string> MoneyConverter = new(
        money => JsonSerializer.Serialize(money, (JsonSerializerOptions?)null),
        json => JsonSerializer.Deserialize<Money>(json, (JsonSerializerOptions?)null)!);

    public void Configure(EntityTypeBuilder<Listing> entity)
    {
        entity.HasKey(l => l.Id);
        entity.Property(l => l.Id).ValueGeneratedNever();
        entity.Property(l => l.Title).IsRequired();
        entity.Property(l => l.Category).IsRequired();
        entity.Property(l => l.Condition).HasConversion<string>();
        entity.Property(l => l.Status).HasConversion<string>();
        entity.Property(l => l.AskingPrice).HasConversion(MoneyConverter).IsRequired();
        entity.Property(l => l.ImageUrl)
            .HasMaxLength(500)
            .IsRequired(false);

        // Optimistic concurrency: the domain bumps Version on every state change, so two
        // requests that loaded the same version cannot both save (-> ConcurrencyConflictException -> 409).
        entity.Property(l => l.Version).IsConcurrencyToken();

        entity.HasIndex(l => l.Status);
        entity.HasIndex(l => l.Category);

        // --- SOLUȚIA PENTRU BACKLOG (Opțiunea A din review) ---
        // Se aplică constrângerea de integritate referențială pentru SellerId
        // Restrict previne ștergerea unui membru dacă acesta are anunțuri active.
        entity.HasOne<Member>()
              .WithMany()
              .HasForeignKey(l => l.SellerId)
              .OnDelete(DeleteBehavior.Restrict);
    }
}
