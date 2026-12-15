using Microsoft.Extensions.Logging;
using PersonalFinanceTracker.Application.Common;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Domain.Entities;
using Plugin.Firebase.Auth;
using Result = PersonalFinanceTracker.Application.Common.Result;

namespace PersonalFinanceTracker.Infrastructure.Authentication;

/// <summary>
/// Firebase Email/Password auth. The native SDK persists the session on the device, so
/// <see cref="CurrentUser"/> is already populated when the app starts after a previous sign-in.
/// </summary>
public sealed class FirebaseAuthService : IAuthService, ICurrentUserProvider, IDisposable
{
    private readonly IFirebaseAuth _auth;
    private readonly ILogger<FirebaseAuthService> _logger;
    private readonly IDisposable _subscription;

    public FirebaseAuthService(IFirebaseAuth auth, ILogger<FirebaseAuthService> logger)
    {
        _auth = auth;
        _logger = logger;
        _subscription = _auth.AddAuthStateListener(a => AuthStateChanged?.Invoke(this, Map(a.CurrentUser)));
    }

    public event EventHandler<AppUser?>? AuthStateChanged;

    public AppUser? CurrentUser => Map(_auth.CurrentUser);

    public string? UserId => _auth.CurrentUser?.Uid;

    public string RequireUserId() =>
        UserId ?? throw new InvalidOperationException("No signed-in user.");

    public async Task<Result<AppUser>> SignInAsync(string email, string password, CancellationToken ct = default)
    {
        var validation = AuthValidator.ValidateCredentials(email, password);
        if (validation.IsFailure) return Result.Failure<AppUser>(validation.Error);

        try
        {
            // createsUserAutomatically: false -> a typo in the email must NOT create a new account.
            var user = await _auth.SignInWithEmailAndPasswordAsync(email.Trim(), password, createsUserAutomatically: false);
            return Result.Success(Map(user)!);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Sign-in failed");
            return Result.Failure<AppUser>(MapError(ex));
        }
    }

    public async Task<Result> SignOutAsync()
    {
        try
        {
            await _auth.SignOutAsync();
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Sign-out failed");
            return Result.Failure(Error.Unexpected("Could not sign out. Please try again."));
        }
    }

    private static AppUser? Map(IFirebaseUser? user) =>
        user is null ? null : new AppUser(user.Uid, user.Email ?? string.Empty, user.DisplayName);

    private static Error MapError(Exception ex)
    {
        var msg = ex.Message ?? string.Empty;
        bool Has(params string[] keys) => keys.Any(k => msg.Contains(k, StringComparison.OrdinalIgnoreCase));

        if (Has("network", "timeout", "unreachable"))
            return Error.Network("No internet connection. Check your network and try again.");
        if (Has("blocked all requests", "too many", "unusual activity"))
            return Error.Unauthenticated("Too many attempts. Please wait a few minutes and try again.");
        if (Has("credential", "password", "no user record", "malformed", "invalid"))
            return Error.Unauthenticated("Incorrect email or password.");

        // Anything else (e.g. Email/Password not enabled in the console) is shown as-is so setup problems are visible.
        return Error.Unexpected($"Sign-in failed: {msg}");
    }

    public void Dispose() => _subscription.Dispose();
}
