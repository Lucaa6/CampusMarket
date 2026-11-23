using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Members.GetMyReservations;

public static class MyReservationsEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/{id:guid}/reservations", Handle).WithName("GetMyReservations").RequireAuthorization();

    private static async Task<Results<Ok<GetMyReservationsResponse>, NotFound<ProblemDetails>>> Handle(
        Guid id,
        IQueryHandler<GetMyReservationsQuery, Result<GetMyReservationsResponse>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetMyReservationsQuery(id), cancellationToken);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value!)
            : ProblemResults.NotFound(result.Error!.Message);
    }
}

