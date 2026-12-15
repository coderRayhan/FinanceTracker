namespace PersonalFinanceTracker.Application.Interfaces;

public interface IClock { DateTimeOffset UtcNow { get; } }
