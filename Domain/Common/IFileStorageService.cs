namespace CampusMarket.Domain.Common;

public interface IFileStorageService
{
    Task<string> SaveImageAsync(Stream fileStream, string originalFileName, CancellationToken ct = default);
    Task DeleteImageAsync(string? imageUrl, CancellationToken ct = default);
}