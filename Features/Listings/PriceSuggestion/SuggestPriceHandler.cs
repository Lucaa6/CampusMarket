using CampusMarket.Domain.Listings;
using CampusMarket.Features.Shared;
using Microsoft.Extensions.ML;

namespace CampusMarket.Features.Listings.PriceSuggestion;

public sealed class SuggestPriceHandler(
    IServiceProvider serviceProvider,
    IListingRepository listingRepository,
    PriceModelMetadata metadata)
    : IQueryHandler<SuggestPriceQuery, Result<SuggestPriceResponse>>
{
    public async Task<Result<SuggestPriceResponse>> HandleAsync(
        SuggestPriceQuery query,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query.Category))
            return Result<SuggestPriceResponse>.Failure(Error.Validation("Category is required."));

        if (query.AgeInMonths < 0)
            return Result<SuggestPriceResponse>.Failure(Error.Validation("AgeInMonths cannot be negative."));

        if (query.ListPrice <= 0)
            return Result<SuggestPriceResponse>.Failure(Error.Validation("ListPrice must be greater than zero."));

        var category = query.Category.Trim();
        var rmse = Math.Round(metadata.Rmse, 2);

        var isKnownInModel = metadata.KnownCategories.Contains(category);
        var hasRealSales = false;

        if (!isKnownInModel)
        {
            var soldInCategory = await listingRepository.GetAllAsync(
                category: category,
                status: ListingStatus.Sold,
                pageNumber: 1,
                pageSize: 1,
                cancellationToken: cancellationToken);

            hasRealSales = soldInCategory.Count > 0;
        }

        var predictionPool = serviceProvider.GetService<PredictionEnginePool<PriceModelInput, PriceModelOutput>>();

        if (predictionPool is null || (!isKnownInModel && !hasRealSales))
        {
            var conditionFactor = query.Condition switch
            {
                ListingCondition.New => 0.90m,
                ListingCondition.Good => 0.72m,
                ListingCondition.Worn => 0.48m,
                _ => 0.70m
            };

            var ageFactor = Math.Max(0.55m, 1.0m - (query.AgeInMonths * 0.012m));
            var fallbackPrice = Math.Max(1m, Math.Round(query.ListPrice * conditionFactor * ageFactor, 2));
            var fallbackMin = Math.Max(1m, Math.Round(fallbackPrice - rmse, 2));
            var fallbackMax = Math.Round(fallbackPrice + rmse, 2);

            var fallbackMessage = predictionPool is null
                ? "Modelul ML.NET nu este încărcat — s-a aplicat o estimare orientativă."
                : $"Categorie fără istoric de vânzări ('{category}' — Cold Start). S-a aplicat o estimare orientativă.";

            return Result<SuggestPriceResponse>.Success(new SuggestPriceResponse(
                SuggestedPrice: fallbackPrice,
                MinPrice: fallbackMin,
                MaxPrice: fallbackMax,
                Rmse: rmse,
                Currency: "RON",
                IsColdStart: true,
                Message: fallbackMessage));
        }

        var input = new PriceModelInput
        {
            Category = category,
            Condition = query.Condition.ToString(),
            AgeInMonths = query.AgeInMonths,
            ListPrice = (float)query.ListPrice
        };

        var prediction = predictionPool.Predict("PriceSuggestionModel", input);
        var suggestedPrice = Math.Max(1m, Math.Round((decimal)prediction.Score, 2));
        var minPrice = Math.Max(1m, Math.Round(suggestedPrice - rmse, 2));
        var maxPrice = Math.Round(suggestedPrice + rmse, 2);

        return Result<SuggestPriceResponse>.Success(new SuggestPriceResponse(
            SuggestedPrice: suggestedPrice,
            MinPrice: minPrice,
            MaxPrice: maxPrice,
            Rmse: rmse,
            Currency: "RON",
            IsColdStart: false,
            Message: null));
    }
}
