namespace PersonalFinanceTracker.Application.Common;

/// <summary>Turns infrastructure exceptions into one consistent, user-facing Error.</summary>
public static class ErrorMapper
{
    public static Error From(Exception ex)
    {
        var msg = ex.Message ?? string.Empty;
        bool Has(params string[] keys) => keys.Any(k => msg.Contains(k, StringComparison.OrdinalIgnoreCase));

        if (ex is ArgumentException && ex is not ArgumentNullException)
            return Error.Validation(msg);
        if (Has("unavailable", "network", "offline", "timeout", "unreachable", "deadline"))
            return Error.Network("Can't reach the server. Check your internet connection and try again.");
        if (Has("permission", "unauthenticated"))
            return Error.Unauthenticated("You don't have permission to access this data. Please sign in again.");
        return Error.Unexpected($"Something went wrong: {msg}");
    }
}
