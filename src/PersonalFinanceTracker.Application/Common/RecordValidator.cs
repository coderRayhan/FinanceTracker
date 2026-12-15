using PersonalFinanceTracker.Domain.Models;

namespace PersonalFinanceTracker.Application.Common;

/// <summary>Friendly validation shared by Income, Expense and Expected Expense.</summary>
public static class RecordValidator
{
    public const int MaxLabelLength = 100;

    public static Result Validate(string labelName, string? label, decimal? amount)
    {
        if (string.IsNullOrWhiteSpace(label))
            return Result.Failure(Error.Validation($"{labelName} is required."));
        if (label.Trim().Length > MaxLabelLength)
            return Result.Failure(Error.Validation($"{labelName} must be {MaxLabelLength} characters or fewer."));
        if (amount is null)
            return Result.Failure(Error.Validation("Amount is required."));
        if (amount <= 0m)
            return Result.Failure(Error.Validation("Amount must be greater than zero."));
        if (amount > Money.MaxAmount)
            return Result.Failure(Error.Validation("Amount is too large."));
        return Result.Success();
    }
}
