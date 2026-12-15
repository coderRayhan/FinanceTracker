using PersonalFinanceTracker.Application.Common;
using PersonalFinanceTracker.Domain.Entities;

namespace PersonalFinanceTracker.Application.Interfaces;

public interface IAuthService
{
    AppUser? CurrentUser { get; }
    bool IsSignedIn => CurrentUser is not null;
    event EventHandler<AppUser?>? AuthStateChanged;
    Task<Result<AppUser>> SignInAsync(string email, string password, CancellationToken ct = default);
    Task<Result> SignOutAsync();
}

/// <summary>Lets repositories scope data to the signed-in user without knowing about Firebase Auth.</summary>
public interface ICurrentUserProvider
{
    string? UserId { get; }
    string RequireUserId();
}
