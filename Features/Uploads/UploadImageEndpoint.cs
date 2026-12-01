using CampusMarket.Domain.Common;

namespace CampusMarket.Features.Uploads;

public static class UploadImageEndpoint
{
    public static IEndpointRouteBuilder MapUploadImageEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/uploads/images", async (
                IFormFile file,
                IFileStorageService storage,
                CancellationToken ct) =>
            {
                if (file is null || file.Length == 0)
                {
                    return Results.BadRequest(new { detail = "Nicio imagine nu a fost trimisă." });
                }

                try
                {
                    await using var stream = file.OpenReadStream();
                    var imageUrl = await storage.SaveImageAsync(stream, file.FileName, ct);
                    return Results.Ok(new { imageUrl });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new { detail = ex.Message });
                }
            })
            .RequireAuthorization()
            .DisableAntiforgery()
            .WithTags("Uploads");

        return app;
    }
}