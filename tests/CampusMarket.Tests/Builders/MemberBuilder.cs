using CampusMarket.Domain.Members;

namespace CampusMarket.Tests.Builders;

public static class MemberBuilder
{
    public static Member Create(string email = "ana.pop@campus.ro", DateTimeOffset? registeredAt = null) =>
        new("Ana", "Pop", email, passwordHash: "", registeredAt: registeredAt);
}
