using CampusMarket.Features.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CampusMarket.Features.Members.Login;

public static class LoginEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/login", Handle).WithName("LoginMember");

    private static async Task<Results<Ok<LoginResponse>, BadRequest<ProblemDetails>>> Handle(
        LoginRequest request,
        ICommandHandler<LoginCommand, Result<LoginResponse>> handler,
        CancellationToken cancellationToken)
    {
        var command = new LoginCommand(request.Email, request.Password);
        var result = await handler.HandleAsync(command, cancellationToken);

        if (result.IsSuccess)
            return TypedResults.Ok(result.Value!);

        // Orice eroare (parolă/email greșit) va ajunge aici ca o problemă de validare (Bad Request / 400)
        return ProblemResults.Invalid(result.Error!.Message);
    }
}