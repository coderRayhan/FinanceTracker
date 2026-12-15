using Microsoft.Extensions.Logging;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Domain.Entities;
using PersonalFinanceTracker.Domain.Interfaces;
using PersonalFinanceTracker.Domain.Models;
using PersonalFinanceTracker.Infrastructure.Firebase;
using Plugin.Firebase.Firestore;

namespace PersonalFinanceTracker.Infrastructure.Repositories;

public sealed class FirestoreIncomeRepository
    : FirestoreRecordRepository<IncomeRecord, IncomeDocument>, IIncomeRepository
{
    public FirestoreIncomeRepository(IFirebaseFirestore db, ICurrentUserProvider user, ILogger<FirestoreIncomeRepository> logger)
        : base(db, user, logger) { }

    protected override string CollectionPath(string uid) => FirestorePaths.IncomeCollection(uid);

    protected override IncomeDocument ToDocument(IncomeRecord r) => new()
    {
        Id = r.Id, Source = r.Source, AmountMinor = Money.ToMinorUnits(r.Amount),
        Month = r.Period.Month, Year = r.Period.Year,
        TransactionDate = r.TransactionDate, CreatedAt = r.CreatedAt, UpdatedAt = r.UpdatedAt
    };

    protected override IncomeRecord ToRecord(IncomeDocument d, string id) =>
        new(id, d.Source, Money.FromMinorUnits(d.AmountMinor), new Period(d.Year, d.Month),
            d.TransactionDate, d.CreatedAt, d.UpdatedAt);
}

public sealed class FirestoreExpenseRepository
    : FirestoreRecordRepository<ExpenseRecord, ExpenseDocument>, IExpenseRepository
{
    public FirestoreExpenseRepository(IFirebaseFirestore db, ICurrentUserProvider user, ILogger<FirestoreExpenseRepository> logger)
        : base(db, user, logger) { }

    protected override string CollectionPath(string uid) => FirestorePaths.ExpensesCollection(uid);

    protected override ExpenseDocument ToDocument(ExpenseRecord r) => new()
    {
        Id = r.Id, ExpenseKhat = r.ExpenseKhat, AmountMinor = Money.ToMinorUnits(r.Amount),
        Month = r.Period.Month, Year = r.Period.Year,
        TransactionDate = r.TransactionDate, CreatedAt = r.CreatedAt, UpdatedAt = r.UpdatedAt
    };

    protected override ExpenseRecord ToRecord(ExpenseDocument d, string id) =>
        new(id, d.ExpenseKhat, Money.FromMinorUnits(d.AmountMinor), new Period(d.Year, d.Month),
            d.TransactionDate, d.CreatedAt, d.UpdatedAt);
}

public sealed class FirestoreExpectedExpenseRepository
    : FirestoreRecordRepository<ExpectedExpenseRecord, ExpectedExpenseDocument>, IExpectedExpenseRepository
{
    public FirestoreExpectedExpenseRepository(IFirebaseFirestore db, ICurrentUserProvider user, ILogger<FirestoreExpectedExpenseRepository> logger)
        : base(db, user, logger) { }

    protected override string CollectionPath(string uid) => FirestorePaths.ExpectedExpensesCollection(uid);

    protected override ExpectedExpenseDocument ToDocument(ExpectedExpenseRecord r) => new()
    {
        Id = r.Id, ExpenseKhat = r.ExpenseKhat, AmountMinor = Money.ToMinorUnits(r.Amount),
        Month = r.Period.Month, Year = r.Period.Year,
        TransactionDate = r.TransactionDate, CreatedAt = r.CreatedAt, UpdatedAt = r.UpdatedAt
    };

    protected override ExpectedExpenseRecord ToRecord(ExpectedExpenseDocument d, string id) =>
        new(id, d.ExpenseKhat, Money.FromMinorUnits(d.AmountMinor), new Period(d.Year, d.Month),
            d.TransactionDate, d.CreatedAt, d.UpdatedAt);
}
