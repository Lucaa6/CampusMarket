using CampusMarket.Domain.Chat;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusMarket.Infrastructure.Sqlite.Configurations;

public sealed class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> entity)
    {
        entity.HasKey(c => c.Id);
        entity.Property(c => c.Id).ValueGeneratedNever();

        // One conversation per (listing, buyer) pair.
        entity.HasIndex(c => new { c.ListingId, c.BuyerId }).IsUnique();

        entity.HasIndex(c => c.BuyerId);
        entity.HasIndex(c => c.SellerId);

        // EF Core navigation — messages owned by conversation.
        entity.HasMany(c => c.Messages)
              .WithOne()
              .HasForeignKey(m => m.ConversationId)
              .OnDelete(DeleteBehavior.Cascade);
    }
}
