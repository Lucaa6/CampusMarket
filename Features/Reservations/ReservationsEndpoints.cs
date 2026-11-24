using CampusMarket.Features.Reservations.CancelReservation;

namespace CampusMarket.Features.Reservations;

public static class ReservationsEndpoints
{
    public static IEndpointRouteBuilder MapReservationsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/reservations").WithTags("Reservations").RequireAuthorization();

        CancelReservationEndpoint.Map(group);

        return app;
    }
}

