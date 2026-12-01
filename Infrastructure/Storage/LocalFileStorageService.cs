using CampusMarket.Domain.Common;
using Microsoft.AspNetCore.Hosting;

namespace CampusMarket.Infrastructure.Storage;

public sealed class LocalFileStorageService(IWebHostEnvironment env) : IFileStorageService
{
    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".webp" };

    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    public async Task<string> SaveImageAsync(
        Stream fileStream,
        string originalFileName,
        CancellationToken ct = default)
    {
        var ext = Path.GetExtension(originalFileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
        {
            throw new InvalidOperationException("Format neacceptat. Folosește JPG, PNG sau WebP.");
        }

        if (fileStream.Length == 0 || fileStream.Length > MaxFileSizeBytes)
        {
            throw new InvalidOperationException("Imaginea trebuie să fie între 1 byte și 5 MB.");
        }

        var webRoot = string.IsNullOrWhiteSpace(env.WebRootPath)
            ? Path.Combine(env.ContentRootPath, "wwwroot")
            : env.WebRootPath;

        var uploadsDir = Path.Combine(webRoot, "uploads", "listings");
        Directory.CreateDirectory(uploadsDir);

        var safeFileName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        var fullPath = Path.Combine(uploadsDir, safeFileName);

        await using var output = new FileStream(fullPath, FileMode.Create);
        await fileStream.CopyToAsync(output, ct);

        return $"/uploads/listings/{safeFileName}";
    }

    public Task DeleteImageAsync(string? imageUrl, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(imageUrl) || !imageUrl.StartsWith("/uploads/listings/"))
        {
            return Task.CompletedTask;
        }

        var webRoot = string.IsNullOrWhiteSpace(env.WebRootPath)
            ? Path.Combine(env.ContentRootPath, "wwwroot")
            : env.WebRootPath;

        var fileName = Path.GetFileName(imageUrl);
        var fullPath = Path.Combine(webRoot, "uploads", "listings", fileName);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }
}