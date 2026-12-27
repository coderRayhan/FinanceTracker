using PersonalFinanceTracker.Application.Common;
using PersonalFinanceTracker.Application.DTOs;
using PersonalFinanceTracker.Domain.Models;

namespace PersonalFinanceTracker.Application.Interfaces;

public interface IRecurringService
{
    Task<Result<IReadOnlyList<RecurringDto>>> GetAllAsync(CancellationToken ct = default);

    /// <summary>Creates a monthly rule. <paramref name="lastGenerated"/> is the month that already has its entry
    /// (the one just saved); entries are generated for the months after it.</summary>
    Task<Result> CreateAsync(RecurringKind kind, string label, decimal amount, Period lastGenerated, CancellationToken ct = default);

    /// <summary>New amount for future months only.</summary>
    Task<Result> UpdateAmountAsync(string id, decimal amount, CancellationToken ct = default);

    /// <summary>Stops the rule. Entries already created stay.</summary>
    Task<Result> DeleteAsync(string id, CancellationToken ct = default);

    /// <summary>Creates any missing monthly entries up to the current month. Runs at most once per day unless forced.
    /// Returns how many entries were created.</summary>
    Task<Result<int>> ApplyDueAsync(bool force = false, CancellationToken ct = default);
}
