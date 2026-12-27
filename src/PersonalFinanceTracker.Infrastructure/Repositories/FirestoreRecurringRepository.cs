using Microsoft.Extensions.Logging;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Domain.Entities;
using PersonalFinanceTracker.Domain.Interfaces;
using PersonalFinanceTracker.Domain.Models;
using PersonalFinanceTracker.Infrastructure.Firebase;
using Plugin.Firebase.Firestore;

namespace PersonalFinanceTracker.Infrastructure.Repositories;

public sealed class FirestoreRecurringRepository : IRecurringRepository
{
    private static readonly TimeSpan WriteAckTimeout = TimeSpan.FromSeconds(4);

    private readonly IFirebaseFirestore _db;
    private readonly ICurrentUserProvider _user;
    private readonly ILogger<FirestoreRecurringRepository> _logger;

    public FirestoreRecurringRepository(IFirebaseFirestore db, ICurrentUserProvider user, ILogger<FirestoreRecurringRepository> logger)
    {
        _db = db;
        _user = user;
        _logger = logger;
    }

    public async Task<IReadOnlyList<RecurringTemplate>> GetAllAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var snapshot = await Collection().GetDocumentsAsync<RecurringDocument>();
        var result = new List<RecurringTemplate>();
        foreach (var snap in snapshot.Documents)
        {
            if (snap.Data is null) continue;
            try { result.Add(ToTemplate(snap.Data, snap.Reference.Id)); }
            catch (Exception ex) { _logger.LogWarning(ex, "Skipping invalid recurring document {Id}", snap.Reference.Id); }
        }
        return result;
    }

    public async Task<RecurringTemplate?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var snapshot = await Collection().GetDocument(id).GetDocumentSnapshotAsync<RecurringDocument>();
        var data = snapshot?.Data;
        return data is null || data.AmountMinor <= 0 ? null : ToTemplate(data, id);
    }

    public Task AddAsync(RecurringTemplate template, CancellationToken ct = default) => Save(template, ct);

    public Task UpdateAsync(RecurringTemplate template, CancellationToken ct = default) => Save(template, ct);

    public async Task DeleteAsync(string id, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        await AwaitWriteAsync(Collection().GetDocument(id).DeleteDocumentAsync());
    }

    private async Task Save(RecurringTemplate t, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var doc = new RecurringDocument
        {
            Id = t.Id, Kind = t.Kind.ToString(), Label = t.Label, AmountMinor = Money.ToMinorUnits(t.Amount),
            LastYear = t.LastGenerated.Year, LastMonth = t.LastGenerated.Month,
            CreatedAt = t.CreatedAt, UpdatedAt = t.UpdatedAt
        };
        await AwaitWriteAsync(Collection().GetDocument(t.Id).SetDataAsync(doc));
    }

    private static RecurringTemplate ToTemplate(RecurringDocument d, string id)
    {
        if (!Enum.TryParse<RecurringKind>(d.Kind, out var kind))
            throw new InvalidOperationException($"Unknown recurring kind '{d.Kind}'.");
        return new RecurringTemplate(id, kind, d.Label, Money.FromMinorUnits(d.AmountMinor),
            new Period(d.LastYear, d.LastMonth), d.CreatedAt, d.UpdatedAt);
    }

    private ICollectionReference Collection() => _db.GetCollection(FirestorePaths.RecurringCollection(_user.RequireUserId()));

    // Same offline rule as the record repositories: do not make the UI wait for a server ack that cannot arrive offline.
    private async Task AwaitWriteAsync(Task write)
    {
        var finished = await Task.WhenAny(write, Task.Delay(WriteAckTimeout));
        if (finished == write) { await write; return; }
        _ = write.ContinueWith(t => _logger.LogWarning(t.Exception, "Queued write failed later"), TaskContinuationOptions.OnlyOnFaulted);
    }
}
