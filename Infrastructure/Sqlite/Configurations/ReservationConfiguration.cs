using CampusMarket.Domain.Reservations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusMarket.Infrastructure.Sqlite.Configurations;

public sealed class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> entity)
    {
        entity.HasKey(r => r.Id);
        entity.Property(r => r.Id).ValueGeneratedNever();
        entity.Property(r => r.Status).HasConversion<string>();

        // ListingId is deliberately a plain column (no FK), matching the
        // in-memory behavior where deleting a listing never touched reservations.
        //
        // Partial unique index = second line of defence for "the hard rule": even if the Version
        // check were bypassed, the database refuses two Active reservations for the same listing.
        // (Same idea as the unique (EventId, ParticipantId) index in CampusHub's registrations.)
        entity.HasIndex(r => r.ListingId)
              .IsUnique()
              .HasFilter("\"Status\" = 'Active'");

        entity.HasIndex(r => r.BuyerId);
    }
}
