namespace CampusMarket.Tests;

/// <summary>
/// Fixed identifiers shared by the tests. Using constants instead of Guid.NewGuid() keeps
/// every run identical, so a failure can always be reproduced.
/// </summary>
public static class TestIds
{
    public static readonly Guid Seller = new("00000000-0000-0000-0000-000000000001");
    public static readonly Guid Buyer = new("00000000-0000-0000-0000-000000000002");
    public static readonly Guid Member = new("00000000-0000-0000-0000-000000000003");
    public static readonly Guid OtherMember = new("00000000-0000-0000-0000-000000000004");
    public static readonly Guid Listing = new("00000000-0000-0000-0000-000000000005");
    public static readonly Guid Unknown = new("00000000-0000-0000-0000-0000000000ff");
}
