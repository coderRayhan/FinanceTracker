using PersonalFinanceTracker.Application.Interfaces;

namespace PersonalFinanceTracker.Application.Services;

public sealed class SystemClock : IClock { public DateTimeOffset UtcNow => DateTimeOffset.UtcNow; }
