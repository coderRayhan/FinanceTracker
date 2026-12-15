namespace PersonalFinanceTracker.Domain.Entities;

public sealed record AppUser(string Uid, string Email, string? DisplayName);
