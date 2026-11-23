namespace CampusMarket.Domain.Common;

/// <summary>
/// Raised by repositories when a write loses a race with another request
/// (stale <c>Version</c>, or a database constraint such as "one active reservation per listing").
/// Handlers translate it into a 409 Conflict.
/// </summary>
public sealed class ConcurrencyConflictException : Exception
{
    public ConcurrencyConflictException()
        : base("The resource was modified by another request. Reload it and try again.")
    {
    }

    public ConcurrencyConflictException(Exception innerException)
        : base("The resource was modified by another request. Reload it and try again.", innerException)
    {
    }
}
