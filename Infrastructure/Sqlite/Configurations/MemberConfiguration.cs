using CampusMarket.Domain.Members;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusMarket.Infrastructure.Sqlite.Configurations;

public sealed class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> entity)
    {
        entity.HasKey(m => m.Id);
        entity.Property(m => m.Id).ValueGeneratedNever();
        entity.Property(m => m.FirstName).IsRequired();
        entity.Property(m => m.LastName).IsRequired();
        entity.Property(m => m.Email).IsRequired();

        // The real guard for "one account per e-mail": the in-memory pre-check in MemberDirectory
        // cannot stop two concurrent requests. E-mails are stored lower-cased by the domain.
        entity.HasIndex(m => m.Email).IsUnique();

        // Reservation.BuyerId is the member that owns the reservation.
        entity.HasMany(m => m.Reservations)
              .WithOne()
              .HasForeignKey(r => r.BuyerId)
              .OnDelete(DeleteBehavior.Cascade);
    }
}
