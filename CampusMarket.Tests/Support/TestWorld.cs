using CampusMarket.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Features.Listings.ConfirmSale;
using CampusMarket.Features.Listings.CreateListing;
using CampusMarket.Features.Listings.GetListingById;
using CampusMarket.Features.Listings.GetListings;
using CampusMarket.Features.Listings.PublishListing;
using CampusMarket.Features.Listings.ReserveListing;
using CampusMarket.Features.Members.CreateMember;
using CampusMarket.Features.Members.GetMyReservations;
using CampusMarket.Features.Reservations.CancelReservation;
using CampusMarket.Features.Reservations.ExpireReservations;
using CampusMarket.Infrastructure;

namespace CampusMarket.Tests.Support;

/// <summary>Wires the real handlers to the in-memory store and a fake clock. One world per test.</summary>
public sealed class TestWorld
{
    public FakeClock Clock { get; } = new(new DateTimeOffset(2026, 10, 18, 9, 0, 0, TimeSpan.Zero));
    public IListingRepository Listings { get; }
    public IMemberRepository Members { get; }
    public IUnitOfWork UnitOfWork { get; }
    public ReservationExpiryService Expiry { get; }

    public CreateMemberHandler CreateMember { get; }
    public CreateListingHandler CreateListing { get; }
    public PublishListingHandler Publish { get; }
    public GetListingsHandler GetListings { get; }
    public GetListingByIdHandler GetListingById { get; }
    public ReserveListingHandler Reserve { get; }
    public CancelReservationHandler Cancel { get; }
    public ConfirmSaleHandler ConfirmSale { get; }
    public GetMyReservationsHandler MyReservations { get; }

    public TestWorld()
    {
        var store = new InMemoryStore();
        Listings = new InMemoryListingRepository(store);
        Members = new InMemoryMemberRepository(store);
        UnitOfWork = new InMemoryUnitOfWork(store);
        Expiry = new ReservationExpiryService(Listings, Members, UnitOfWork, Clock);

        CreateMember = new CreateMemberHandler(Members, Clock);
        CreateListing = new CreateListingHandler(Listings, Members, Clock);
        Publish = new PublishListingHandler(Listings, UnitOfWork);
        GetListings = new GetListingsHandler(Listings);
        GetListingById = new GetListingByIdHandler(Listings);
        Reserve = new ReserveListingHandler(Listings, Members, UnitOfWork, Expiry, Clock);
        Cancel = new CancelReservationHandler(Listings, Members, UnitOfWork, Clock);
        ConfirmSale = new ConfirmSaleHandler(Listings, Members, UnitOfWork, Clock);
        MyReservations = new GetMyReservationsHandler(Members, Listings, Clock);
    }

    public Member AddMember(string name = "member")
    {
        var member = new Member(name, "Test", $"{name}-{Guid.NewGuid():N}@campus.ro", Clock.GetUtcNow());
        Members.Add(member);
        return member;
    }

    public Listing AddListing(
        Member seller,
        bool published = true,
        string category = "Books",
        decimal price = 100,
        ListingCondition condition = ListingCondition.Good)
    {
        var listing = new Listing(seller.Id, "Some item", category, condition, 6, new Money(price), Clock.GetUtcNow());
        if (published)
            listing.Publish();

        Listings.Add(listing);
        return listing;
    }

    /// <summary>Reserves through the real handler and returns the reservation id.</summary>
    public Guid ReserveOrFail(Listing listing, Member buyer)
    {
        var result = Reserve.Handle(new ReserveListingCommand(listing.Id, buyer.Id, null));
        Assert.True(result.IsSuccess);
        return result.Value.ReservationId;
    }
}
