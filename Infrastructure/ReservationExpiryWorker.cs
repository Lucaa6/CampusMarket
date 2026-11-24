using CampusMarket.Features.Reservations.ExpireReservations;
using CampusMarket.Features.Shared;

namespace CampusMarket.Infrastructure;

/// <summary>
/// Gives listings back to the market when a reservation's 48h window passes without a sale.
/// Without it a listing would stay "Reserved" forever if the buyer never cancels.
/// </summary>
public sealed class ReservationExpiryWorker : BackgroundService
{
    public const string IntervalSecondsKey = "ReservationExpiry:IntervalSeconds";
    private const int DefaultIntervalSeconds = 60;

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<ReservationExpiryWorker> _logger;
    private readonly TimeSpan _interval;

    public ReservationExpiryWorker(
        IServiceScopeFactory scopeFactory,
        TimeProvider timeProvider,
        IConfiguration configuration,
        ILogger<ReservationExpiryWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _timeProvider = timeProvider;
        _logger = logger;
        _interval = TimeSpan.FromSeconds(Math.Max(1, configuration.GetValue(IntervalSecondsKey, DefaultIntervalSeconds)));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // The first sweep happens after one interval, so it never races with database creation at startup.
        using var timer = new PeriodicTimer(_interval, _timeProvider);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                // Handlers are scoped (so is the DbContext): a fresh scope per sweep, never a captured one.
                using var scope = _scopeFactory.CreateScope();
                var handler = scope.ServiceProvider
                    .GetRequiredService<ICommandHandler<ExpireReservationsCommand, Result<ExpireReservationsResponse>>>();

                var result = await handler.HandleAsync(new ExpireReservationsCommand(), stoppingToken);
                if (result.IsSuccess && result.Value!.ExpiredCount > 0)
                    _logger.LogInformation("Expired {Count} overdue reservation(s).", result.Value.ExpiredCount);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // A failed sweep must not stop the worker; the next tick retries.
                _logger.LogError(ex, "Reservation expiry sweep failed.");
            }
        }
    }
}
