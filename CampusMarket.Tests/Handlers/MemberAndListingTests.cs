using CampusMarket.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Features.Listings.CreateListing;
using CampusMarket.Features.Listings.GetListings;
using CampusMarket.Features.Members.CreateMember;
using CampusMarket.Tests.Support;

namespace CampusMarket.Tests.Handlers;

public class MemberAndListingTests
{
    private readonly TestWorld _w = new();

    [Fact]
    public void Creating_a_member_normalizes_the_email()
    {
        var result = _w.CreateMember.Handle(new CreateMemberCommand("Ana", "Pop", "  ANA@Campus.ro "));

        Assert.True(result.IsSuccess);
        Assert.Equal("ana@campus.ro", result.Value.Email);
    }

    [Fact]
    public void A_duplicate_email_is_rejected_whatever_its_casing()
    {
        _w.CreateMember.Handle(new CreateMemberCommand("Ana", "Pop", "ana@campus.ro"));

        var result = _w.CreateMember.Handle(new CreateMemberCommand("Alt", "Pop", "ANA@campus.ro"));

        Assert.Equal("member.email_taken", result.Error!.Code);
    }

    [Fact]
    public void An_invalid_email_is_rejected()
    {
        var result = _w.CreateMember.Handle(new CreateMemberCommand("Ana", "Pop", "not-an-email"));

        Assert.Equal(ErrorType.Validation, result.Error!.Type);
    }

    [Fact]
    public void A_new_listing_starts_as_a_draft()
    {
        var seller = _w.AddMember("seller");

        var result = _w.CreateListing.Handle(
            new CreateListingCommand(seller.Id, "CLRS", "Textbooks", ListingCondition.Good, 12, 100, null));

        Assert.True(result.IsSuccess);
        Assert.Equal(ListingStatus.Draft, result.Value.Status);
        Assert.Equal("RON", result.Value.Currency);
    }

    [Fact]
    public void A_listing_needs_an_existing_seller()
    {
        var result = _w.CreateListing.Handle(
            new CreateListingCommand(Guid.NewGuid(), "CLRS", "Textbooks", ListingCondition.Good, 12, 100, null));

        Assert.Equal(ErrorType.NotFound, result.Error!.Type);
    }

    [Fact]
    public void A_negative_price_is_rejected()
    {
        var seller = _w.AddMember("seller");

        var result = _w.CreateListing.Handle(
            new CreateListingCommand(seller.Id, "CLRS", "Textbooks", ListingCondition.Good, 12, -5, null));

        Assert.Equal(ErrorType.Validation, result.Error!.Type);
    }

    [Fact]
    public void An_empty_category_is_rejected()
    {
        var seller = _w.AddMember("seller");

        var result = _w.CreateListing.Handle(
            new CreateListingCommand(seller.Id, "CLRS", " ", ListingCondition.Good, 12, 100, null));

        Assert.Equal(ErrorType.Validation, result.Error!.Type);
    }

    [Fact]
    public void Publishing_moves_a_draft_to_active_and_bumps_the_version()
    {
        var seller = _w.AddMember("seller");
        var listing = _w.AddListing(seller, published: false);

        var result = _w.Publish.Handle(new(listing.Id, seller.Id));

        Assert.Equal(ListingStatus.Active, result.Value.Status);
        Assert.Equal(listing.Version + 1, result.Value.Version);
    }

    [Fact]
    public void Only_the_seller_can_publish()
    {
        var seller = _w.AddMember("seller");
        var listing = _w.AddListing(seller, published: false);

        var result = _w.Publish.Handle(new(listing.Id, _w.AddMember("other").Id));

        Assert.Equal(ErrorType.Forbidden, result.Error!.Type);
    }

    [Fact]
    public void Publishing_twice_fails()
    {
        var seller = _w.AddMember("seller");
        var listing = _w.AddListing(seller, published: false);
        _w.Publish.Handle(new(listing.Id, seller.Id));

        var result = _w.Publish.Handle(new(listing.Id, seller.Id));

        Assert.Equal("listing.not_draft", result.Error!.Code);
    }

    [Fact]
    public void Get_by_id_returns_the_listing_or_not_found()
    {
        var listing = _w.AddListing(_w.AddMember("seller"));

        Assert.Equal(listing.Id, _w.GetListingById.Handle(new(listing.Id)).Value.Id);
        Assert.Equal(ErrorType.NotFound, _w.GetListingById.Handle(new(Guid.NewGuid())).Error!.Type);
    }

    // ---- GetListings

    [Fact]
    public void Search_only_returns_active_listings()
    {
        var seller = _w.AddMember("seller");
        _w.AddListing(seller, published: false);
        var active = _w.AddListing(seller);
        _w.ReserveOrFail(_w.AddListing(seller), _w.AddMember("buyer"));

        var result = _w.GetListings.Handle(new GetListingsQuery(null, null, null));

        Assert.Equal(1, result.Value.TotalCount);
        Assert.Equal(active.Id, result.Value.Items[0].Id);
    }

    [Fact]
    public void Search_filters_by_category_ignoring_case_and_by_price_range()
    {
        var seller = _w.AddMember("seller");
        _w.AddListing(seller, category: "Textbooks", price: 40);
        var match = _w.AddListing(seller, category: "Textbooks", price: 80);
        _w.AddListing(seller, category: "Textbooks", price: 300);
        _w.AddListing(seller, category: "Laptops", price: 80);

        var result = _w.GetListings.Handle(new GetListingsQuery("textBOOKS", 50, 100));

        Assert.Equal(1, result.Value.TotalCount);
        Assert.Equal(match.Id, result.Value.Items[0].Id);
    }

    [Fact]
    public void Search_pages_the_results()
    {
        var seller = _w.AddMember("seller");
        for (var i = 0; i < 5; i++)
        {
            _w.AddListing(seller);
            _w.Clock.Advance(TimeSpan.FromMinutes(1));
        }

        var page3 = _w.GetListings.Handle(new GetListingsQuery(null, null, null, Page: 3, PageSize: 2)).Value;

        Assert.Equal(1, page3.Items.Count);
        Assert.Equal(5, page3.TotalCount);
        Assert.Equal(3, page3.TotalPages);
    }

    [Fact]
    public void Search_rejects_invalid_paging_and_price_ranges()
    {
        Assert.Equal("paging.invalid_page", _w.GetListings.Handle(new GetListingsQuery(null, null, null, Page: 0)).Error!.Code);
        Assert.Equal("paging.invalid_page_size", _w.GetListings.Handle(new GetListingsQuery(null, null, null, PageSize: 101)).Error!.Code);
        Assert.Equal("filter.invalid_price_range", _w.GetListings.Handle(new GetListingsQuery(null, 10, 5)).Error!.Code);
    }
}
