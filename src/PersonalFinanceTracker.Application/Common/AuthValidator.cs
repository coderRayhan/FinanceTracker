using System.Net.Mail;

namespace PersonalFinanceTracker.Application.Common;

/// <summary>Fail-fast input checks so obviously bad input never reaches Firebase.</summary>
public static class AuthValidator
{
    public const int MinPasswordLength = 6; // Firebase's own minimum

    public static Result ValidateCredentials(string? email, string? password)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Result.Failure(Error.Validation("Email is required."));
        if (!MailAddress.TryCreate(email.Trim(), out _))
            return Result.Failure(Error.Validation("Enter a valid email address."));
        if (string.IsNullOrEmpty(password))
            return Result.Failure(Error.Validation("Password is required."));
        if (password.Length < MinPasswordLength)
            return Result.Failure(Error.Validation($"Password must be at least {MinPasswordLength} characters."));
        return Result.Success();
    }
}
