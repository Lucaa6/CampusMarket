using CampusMarket.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Features.Listings.ReserveListing;
using CampusMarket.Tests.Support;

namespace CampusMarket.Tests.Handlers;

public class ReservationLifecycleTests
{
    private readonly TestWorld _w = new();

    // ---- cancel

    [Fact]
    public void Cancelling_releases_the_listing()
    {
        var seller = _w.AddMember("seller");
        var buyer = _w.AddMember("buyer");
        var listing = _w.AddListing(seller);
        var reservationId = _w.ReserveOrFail(listing, buyer);

        var result = _w.Cancel.Handle(new(reservationId, buyer.Id));

        Assert.True(result.IsSuccess);
        Assert.Equal(ListingStatus.Active, _w.Listings.Get(listing.Id)!.Status);
    }

    [Fact]
    public void Only_the_buyer_can_cancel()
    {
        var seller = _w.AddMember("seller");
        var buyer = _w.AddMember("buyer");
        var reservationId = _w.ReserveOrFail(_w.AddListing(seller), buyer);

        var result = _w.Cancel.Handle(new(reservationId, _w.AddMember("other").Id));

        Assert.Equal(ErrorType.Forbidden, result.Error!.Type);
    }

    [Fact]
    public void Cancelling_an_unknown_reservation_is_not_found()
    {
        var result = _w.Cancel.Handle(new(Guid.NewGuid(), _w.AddMember().Id));

        Assert.Equal(ErrorType.NotFound, result.Error!.Type);
    }

    [Fact]
    public void Cancelling_twice_fails()
    {
        var buyer = _w.AddMember("buyer");
        var reservationId = _w.ReserveOrFail(_w.AddListing(_w.AddMember("seller")), buyer);
        _w.Cancel.Handle(new(reservationId, buyer.Id));

        var result = _w.Cancel.Handle(new(reservationId, buyer.Id));

        Assert.Equal("reservation.not_active", result.Error!.Code);
    }

    [Fact]
    public void An_expired_reservation_cannot_be_cancelled()
    {
        var buyer = _w.AddMember("buyer");
        var reservationId = _w.ReserveOrFail(_w.AddListing(_w.AddMember("seller")), buyer);
        _w.Clock.Advance(TimeSpan.FromHours(48) + TimeSpan.FromSeconds(1));

        var result = _w.Cancel.Handle(new(reservationId, buyer.Id));

        Assert.Equal("reservation.expired", result.Error!.Code);
    }

    // ---- confirm sale

    [Fact]
    public void The_seller_can_confirm_a_reserved_listing_as_sold()
    {
        var seller = _w.AddMember("seller");
        var buyer = _w.AddMember("buyer");
        var listing = _w.AddListing(seller);
        _w.ReserveOrFail(listing, buyer);

        var result = _w.ConfirmSale.Handle(new(listing.Id, seller.Id));

        Assert.True(result.IsSuccess);
        Assert.Equal(buyer.Id, result.Value.BuyerId);
        Assert.Equal(ListingStatus.Sold, _w.Listings.Get(listing.Id)!.Status);
    }

    [Fact]
    public void Only_the_seller_can_confirm_the_sale()
    {
        var seller = _w.AddMember("seller");
        var buyer = _w.AddMember("buyer");
        var listing = _w.AddListing(seller);
        _w.ReserveOrFail(listing, buyer);

        var result = _w.ConfirmSale.Handle(new(listing.Id, buyer.Id));

        Assert.Equal(ErrorType.Forbidden, result.Error!.Type);
    }

    [Fact]
    public void A_listing_that_is_not_reserved_cannot_be_sold()
    {
        var seller = _w.AddMember("seller");
        var listing = _w.AddListing(seller);

        var result = _w.ConfirmSale.Handle(new(listing.Id, seller.Id));

        Assert.Equal("listing.not_reserved", result.Error!.Code);
    }

    [Fact]
    public void A_sale_cannot_be_confirmed_after_the_reservation_expired()
    {
        var seller = _w.AddMember("seller");
        var listing = _w.AddListing(seller);
        _w.ReserveOrFail(listing, _w.AddMember("buyer"));
        _w.Clock.Advance(TimeSpan.FromHours(49));

        var result = _w.ConfirmSale.Handle(new(listing.Id, seller.Id));

        Assert.Equal("reservation.expired", result.Error!.Code);
    }

    // ---- expiry

    [Fact]
    public void Right_before_48_hours_the_listing_stays_reserved()
    {
        var listing = _w.AddListing(_w.AddMember("seller"));
        _w.ReserveOrFail(listing, _w.AddMember("buyer"));
        _w.Clock.Advance(TimeSpan.FromHours(47));

        var result = _w.Reserve.Handle(new ReserveListingCommand(listing.Id, _w.AddMember("other").Id, null));

        Assert.Equal(ErrorType.Conflict, result.Error!.Type);
        Assert.Equal(0, _w.Expiry.ReleaseAllExpired());
    }

    [Fact]
    public void After_48_hours_the_next_buyer_can_reserve()
    {
        var listing = _w.AddListing(_w.AddMember("seller"));
        _w.ReserveOrFail(listing, _w.AddMember("buyer"));
        _w.Clock.Advance(TimeSpan.FromHours(48) + TimeSpan.FromSeconds(1));

        var result = _w.Reserve.Handle(new ReserveListingCommand(listing.Id, _w.AddMember("other").Id, null));

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void The_sweep_releases_every_expired_listing()
    {
        var seller = _w.AddMember("seller");
        var buyer = _w.AddMember("buyer");
        var a = _w.AddListing(seller);
        var b = _w.AddListing(seller);
        _w.ReserveOrFail(a, buyer);
        _w.ReserveOrFail(b, buyer);
        _w.Clock.Advance(TimeSpan.FromHours(49));

        var released = _w.Expiry.ReleaseAllExpired();

        Assert.Equal(2, released);
        Assert.Equal(ListingStatus.Active, _w.Listings.Get(a.Id)!.Status);
        Assert.Equal(ListingStatus.Active, _w.Listings.Get(b.Id)!.Status);
    }

    [Fact]
    public void My_reservations_shows_expired_for_a_lapsed_active_reservation()
    {
        var buyer = _w.AddMember("buyer");
        _w.ReserveOrFail(_w.AddListing(_w.AddMember("seller")), buyer);
        _w.Clock.Advance(TimeSpan.FromHours(49));

        var result = _w.MyReservations.Handle(new(buyer.Id));

        Assert.Equal("Expired", result.Value[0].Status);
    }

    [Fact]
    public void My_reservations_of_an_unknown_member_is_not_found()
    {
        var result = _w.MyReservations.Handle(new(Guid.NewGuid()));

        Assert.Equal(ErrorType.NotFound, result.Error!.Type);
    }
}
