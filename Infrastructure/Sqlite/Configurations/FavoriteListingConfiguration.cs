using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusMarket.Infrastructure.Sqlite.Configurations;

// Join entity shared by Member.FavoriteListings and Listing.FavoritedBy.
public sealed class FavoriteListingConfiguration : IEntityTypeConfiguration<FavoriteListing>
{
    public void Configure(EntityTypeBuilder<FavoriteListing> entity)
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
    }
}
