using CampusMarket.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Domain.Members;
using CampusMarket.Features.Listings.ReserveListing;
using CampusMarket.Tests.Support;

namespace CampusMarket.Tests.Handlers;

public class ReserveListingTests
{
    private readonly TestWorld _w = new();

    [Fact]
    public void Reserving_an_active_listing_succeeds_and_marks_it_reserved()
    {
        var seller = _w.AddMember("seller");
        var buyer = _w.AddMember("buyer");
        var listing = _w.AddListing(seller);

        var result = _w.Reserve.Handle(new ReserveListingCommand(listing.Id, buyer.Id, null));

        Assert.True(result.IsSuccess);
        Assert.Equal(ListingStatus.Reserved, _w.Listings.Get(listing.Id)!.Status);
        Assert.Equal(TimeSpan.FromHours(48), result.Value.ExpiresAt - result.Value.CreatedAt);
    }

    [Fact]
    public void Unknown_buyer_is_not_found()
    {
        var listing = _w.AddListing(_w.AddMember("seller"));

        var result = _w.Reserve.Handle(new ReserveListingCommand(listing.Id, Guid.NewGuid(), null));

        Assert.Equal(ErrorType.NotFound, result.Error!.Type);
    }

    [Fact]
    public void Unknown_listing_is_not_found()
    {
        var buyer = _w.AddMember("buyer");

        var result = _w.Reserve.Handle(new ReserveListingCommand(Guid.NewGuid(), buyer.Id, null));

        Assert.Equal("listing.not_found", result.Error!.Code);
    }

    [Fact]
    public void A_seller_cannot_reserve_their_own_listing()
    {
        var seller = _w.AddMember("seller");
        var listing = _w.AddListing(seller);

        var result = _w.Reserve.Handle(new ReserveListingCommand(listing.Id, seller.Id, null));

        Assert.Equal("listing.own_listing", result.Error!.Code);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }

    [Fact]
    public void A_draft_listing_cannot_be_reserved()
    {
        var seller = _w.AddMember("seller");
        var buyer = _w.AddMember("buyer");
        var listing = _w.AddListing(seller, published: false);

        var result = _w.Reserve.Handle(new ReserveListingCommand(listing.Id, buyer.Id, null));

        Assert.Equal("listing.not_active", result.Error!.Code);
    }

    [Fact]
    public void A_sold_listing_cannot_be_reserved()
    {
        var seller = _w.AddMember("seller");
        var buyer = _w.AddMember("buyer");
        var listing = _w.AddListing(seller);
        _w.ReserveOrFail(listing, buyer);
        _w.ConfirmSale.Handle(new(listing.Id, seller.Id));

        var result = _w.Reserve.Handle(new ReserveListingCommand(listing.Id, _w.AddMember("late").Id, null));

        Assert.Equal("listing.sold", result.Error!.Code);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }

    [Fact]
    public void A_buyer_can_hold_at_most_three_active_reservations()
    {
        var seller = _w.AddMember("seller");
        var buyer = _w.AddMember("buyer");
        for (var i = 0; i < Member.MaxActiveReservations; i++)
            _w.ReserveOrFail(_w.AddListing(seller), buyer);

        var result = _w.Reserve.Handle(new ReserveListingCommand(_w.AddListing(seller).Id, buyer.Id, null));

        Assert.Equal("member.too_many_reservations", result.Error!.Code);
    }

    [Fact]
    public void Expired_reservations_do_not_count_toward_the_limit()
    {
        var seller = _w.AddMember("seller");
        var buyer = _w.AddMember("buyer");
        for (var i = 0; i < Member.MaxActiveReservations; i++)
            _w.ReserveOrFail(_w.AddListing(seller), buyer);

        _w.Clock.Advance(TimeSpan.FromHours(49));
        var result = _w.Reserve.Handle(new ReserveListingCommand(_w.AddListing(seller).Id, buyer.Id, null));

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void A_listing_reserved_by_someone_else_returns_conflict()
    {
        var seller = _w.AddMember("seller");
        var listing = _w.AddListing(seller);
        _w.ReserveOrFail(listing, _w.AddMember("first"));

        var result = _w.Reserve.Handle(new ReserveListingCommand(listing.Id, _w.AddMember("second").Id, null));

        Assert.Equal(ErrorType.Conflict, result.Error!.Type);
        Assert.Equal("listing.already_reserved", result.Error.Code);
    }

    [Fact]
    public void A_stale_expected_version_returns_conflict()
    {
        var seller = _w.AddMember("seller");
        var buyer = _w.AddMember("buyer");
        var listing = _w.AddListing(seller);
        var staleVersion = listing.Version - 1;

        var result = _w.Reserve.Handle(new ReserveListingCommand(listing.Id, buyer.Id, staleVersion));

        Assert.Equal(ErrorType.Conflict, result.Error!.Type);
        Assert.Equal(ListingStatus.Active, _w.Listings.Get(listing.Id)!.Status);
    }

    [Fact]
    public void Two_buyers_who_saw_the_same_version_one_wins_and_one_gets_conflict()
    {
        var seller = _w.AddMember("seller");
        var listing = _w.AddListing(seller);
        var seenVersion = listing.Version;

        var first = _w.Reserve.Handle(new ReserveListingCommand(listing.Id, _w.AddMember("a").Id, seenVersion));
        var second = _w.Reserve.Handle(new ReserveListingCommand(listing.Id, _w.AddMember("b").Id, seenVersion));

        Assert.True(first.IsSuccess);
        Assert.Equal(ErrorType.Conflict, second.Error!.Type);
    }

    [Fact]
    public void Fifty_buyers_at_the_same_instant_exactly_one_wins()
    {
        var seller = _w.AddMember("seller");
        var listing = _w.AddListing(seller);
        var buyers = Enumerable.Range(0, 50).Select(i => _w.AddMember($"p{i}")).ToList();
        var results = new System.Collections.Concurrent.ConcurrentBag<Result<ReserveListingResponse>>();

        Parallel.ForEach(buyers, new ParallelOptions { MaxDegreeOfParallelism = 50 },
            b => results.Add(_w.Reserve.Handle(new ReserveListingCommand(listing.Id, b.Id, listing.Version))));

        Assert.Equal(1, results.Count(r => r.IsSuccess));
        Assert.Equal(49, results.Count(r => r.Error?.Type == ErrorType.Conflict));
        Assert.Equal(listing.Version + 1, _w.Listings.Get(listing.Id)!.Version);
    }
}
