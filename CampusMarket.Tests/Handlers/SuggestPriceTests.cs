using CampusMarket.Common;
using CampusMarket.Domain.Listings;
using CampusMarket.Features.Ai.SuggestPrice;

namespace CampusMarket.Tests.Handlers;

public class SuggestPriceTests
{
    private static SuggestPriceHandler HandlerWith(IPriceSuggester suggester) => new(suggester);

    [Fact]
    public void The_fake_suggester_is_deterministic()
    {
        var handler = HandlerWith(new FakePriceSuggester());
        var query = new SuggestPriceQuery("Textbooks", ListingCondition.Good, 12, 100);

        var first = handler.Handle(query).Value;
        var second = handler.Handle(query).Value;

        Assert.Equal(first, second);
        Assert.Equal("fake", first.Source);
    }

    [Fact]
    public void The_range_surrounds_the_suggestion_and_a_worn_item_costs_less_than_a_new_one()
    {
        var handler = HandlerWith(new FakePriceSuggester());

        var fresh = handler.Handle(new SuggestPriceQuery("Laptops", ListingCondition.New, 6, 1000)).Value;
        var worn = handler.Handle(new SuggestPriceQuery("Laptops", ListingCondition.Worn, 6, 1000)).Value;

        Assert.True(fresh.RangeLow < fresh.SuggestedPrice && fresh.SuggestedPrice < fresh.RangeHigh);
        Assert.True(worn.SuggestedPrice < fresh.SuggestedPrice);
    }

    [Fact]
    public void Invalid_input_is_rejected_before_reaching_the_model()
    {
        var handler = HandlerWith(new UnavailablePriceSuggester("MlNet"));

        Assert.Equal("price.invalid_category", handler.Handle(new SuggestPriceQuery(" ", ListingCondition.Good, 1, 10)).Error!.Code);
        Assert.Equal("price.invalid_age", handler.Handle(new SuggestPriceQuery("x", ListingCondition.Good, -1, 10)).Error!.Code);
        Assert.Equal("price.invalid_list_price", handler.Handle(new SuggestPriceQuery("x", ListingCondition.Good, 1, 0)).Error!.Code);
    }

    [Fact]
    public void When_the_model_is_not_available_the_result_is_unavailable()
    {
        var handler = HandlerWith(new UnavailablePriceSuggester("MlNet"));

        var result = handler.Handle(new SuggestPriceQuery("Textbooks", ListingCondition.Good, 12, 100));

        Assert.Equal(ErrorType.Unavailable, result.Error!.Type);
    }
}
