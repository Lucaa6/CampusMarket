using System.Globalization;
using System.Text;

namespace CampusMarket.Trainer;

public sealed class SyntheticDataGenerator(int seed = 42)
{
    private readonly Random _random = new(seed);

    private static readonly (string Category, float MinList, float MaxList)[] Categories =
    [
        ("Textbooks", 30f, 250f),
        ("Electronics", 150f, 3000f),
        ("Furniture", 40f, 600f),
        ("Clothing", 20f, 180f),
        ("Bicycles", 120f, 900f),
        ("Kitchen", 15f, 150f)
    ];

    private static readonly (string Condition, float Multiplier)[] Conditions =
    [
        ("New", 0.95f),
        ("LikeNew", 0.85f),
        ("Good", 0.72f),
        ("Fair", 0.55f),
        ("Poor", 0.38f)
    ];

    public async Task GenerateAsync(string filePath, int count = 1500, CancellationToken cancellationToken = default)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
        await using var writer = new StreamWriter(stream, Encoding.UTF8);

        await writer.WriteLineAsync("Category,Condition,AgeInMonths,ListPrice,SoldPrice");

        for (var i = 0; i < count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var cat = Categories[_random.Next(Categories.Length)];
            var cond = Conditions[_random.Next(Conditions.Length)];

            var ageMonths = _random.Next(1, 37);
            var listPrice = (float)Math.Round(cat.MinList + (_random.NextDouble() * (cat.MaxList - cat.MinList)), 2);

            var ageFactor = Math.Max(0.55f, 1.0f - (ageMonths * 0.012f));
            var noise = (float)((_random.NextDouble() * 0.14) - 0.07);

            var soldRatio = Math.Clamp((cond.Multiplier * ageFactor) + noise, 0.20f, 1.0f);
            var soldPrice = (float)Math.Round(listPrice * soldRatio, 2);

            var line = string.Create(
                CultureInfo.InvariantCulture,
                $"{cat.Category},{cond.Condition},{ageMonths},{listPrice:F2},{soldPrice:F2}");

            await writer.WriteLineAsync(line);
        }
    }
}

