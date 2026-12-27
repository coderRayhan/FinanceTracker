using PersonalFinanceTracker.Domain.Entities;

namespace PersonalFinanceTracker.Domain.Interfaces;

public interface IRecurringRepository
{
    Task<IReadOnlyList<RecurringTemplate>> GetAllAsync(CancellationToken ct = default);
    Task<RecurringTemplate?> GetByIdAsync(string id, CancellationToken ct = default);
    Task AddAsync(RecurringTemplate template, CancellationToken ct = default);
    Task UpdateAsync(RecurringTemplate template, CancellationToken ct = default);
    Task DeleteAsync(string id, CancellationToken ct = default);
}
