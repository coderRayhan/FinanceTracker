using Microsoft.Extensions.Logging;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Domain.Entities;
using PersonalFinanceTracker.Domain.Interfaces;
using PersonalFinanceTracker.Domain.Models;
using PersonalFinanceTracker.Infrastructure.Firebase;
using Plugin.Firebase.Firestore;

namespace PersonalFinanceTracker.Infrastructure.Repositories;

/// <summary>
/// Generic Firestore access for one user-scoped collection. Queries use equality filters only
/// (year, month), so no composite index is needed, and results are ordered in memory.
/// </summary>
public abstract class FirestoreRecordRepository<TRecord, TDoc> : IPeriodRecordRepository<TRecord>
    where TRecord : FinancialRecord
    where TDoc : RecordDocumentBase, new()
{
    // Firestore completes a write Task only after the SERVER acknowledges it. Offline, the write is
    // queued on the device and syncs later, so we must not make the UI wait for that.
    private static readonly TimeSpan WriteAckTimeout = TimeSpan.FromSeconds(4);

    private readonly IFirebaseFirestore _db;
    private readonly ICurrentUserProvider _user;
    private readonly ILogger _logger;

    protected FirestoreRecordRepository(IFirebaseFirestore db, ICurrentUserProvider user, ILogger logger)
    {
        _db = db;
        _user = user;
        _logger = logger;
    }

    protected abstract string CollectionPath(string uid);
    protected abstract TDoc ToDocument(TRecord record);
    protected abstract TRecord ToRecord(TDoc doc, string id);

    public async Task<IReadOnlyList<TRecord>> GetByPeriodAsync(Period period, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var snapshot = await Collection()
            .WhereEqualsTo("year", period.Year)
            .WhereEqualsTo("month", period.Month)
            .GetDocumentsAsync<TDoc>();
        return Map(snapshot.Documents);
    }

    public async Task<IReadOnlyList<TRecord>> GetByYearAsync(int year, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var snapshot = await Collection().WhereEqualsTo("year", year).GetDocumentsAsync<TDoc>();
        return Map(snapshot.Documents);
    }

    public async Task<TRecord?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var snapshot = await Collection().GetDocument(id).GetDocumentSnapshotAsync<TDoc>();
        var data = snapshot?.Data;
        // A missing document comes back empty; a real one always has a positive amount.
        return data is null || data.AmountMinor <= 0 ? null : ToRecord(data, id);
    }

    public Task AddAsync(TRecord record, CancellationToken ct = default) => Save(record, ct);

    public Task UpdateAsync(TRecord record, CancellationToken ct = default) => Save(record, ct);

    public async Task DeleteAsync(string id, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        await AwaitWriteAsync(Collection().GetDocument(id).DeleteDocumentAsync());
    }

    private async Task Save(TRecord record, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        await AwaitWriteAsync(Collection().GetDocument(record.Id).SetDataAsync(ToDocument(record)));
    }

    private ICollectionReference Collection() => _db.GetCollection(CollectionPath(_user.RequireUserId()));

    private List<TRecord> Map(IEnumerable<IDocumentSnapshot<TDoc>> documents)
    {
        var result = new List<TRecord>();
        foreach (var snap in documents)
        {
            if (snap.Data is null) continue;
            try
            {
                result.Add(ToRecord(snap.Data, snap.Reference.Id));
            }
            catch (Exception ex)
            {
                // One corrupt document must not hide the rest of the month.
                _logger.LogWarning(ex, "Skipping invalid document {Id}", snap.Reference.Id);
            }
        }
        return result.OrderBy(r => r.CreatedAt).ToList();
    }

    private async Task AwaitWriteAsync(Task write)
    {
        var finished = await Task.WhenAny(write, Task.Delay(WriteAckTimeout));
        if (finished == write)
        {
            await write; // surfaces real errors such as permission-denied
            return;
        }

        // No server ack in time: most likely offline. The SDK keeps the write and syncs it later.
        _logger.LogInformation("Write not acknowledged within {Seconds}s; assuming it is queued offline.", WriteAckTimeout.TotalSeconds);
        _ = write.ContinueWith(t => _logger.LogWarning(t.Exception, "Queued write failed later"),
            TaskContinuationOptions.OnlyOnFaulted);
    }
}
