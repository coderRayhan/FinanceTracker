using Plugin.Firebase.Firestore;

namespace PersonalFinanceTracker.Infrastructure.Firebase;

/// <summary>Firestore shape shared by income / expenses / expectedExpenses. Money is stored as integer minor units.</summary>
public abstract class RecordDocumentBase
{
    [FirestoreProperty("id")] public string Id { get; set; } = string.Empty;
    [FirestoreProperty("amountMinor")] public long AmountMinor { get; set; }
    [FirestoreProperty("month")] public int Month { get; set; }
    [FirestoreProperty("year")] public int Year { get; set; }
    [FirestoreProperty("transactionDate")] public DateTimeOffset TransactionDate { get; set; }
    [FirestoreProperty("createdAt")] public DateTimeOffset CreatedAt { get; set; }
    [FirestoreProperty("updatedAt")] public DateTimeOffset UpdatedAt { get; set; }
}

public sealed class IncomeDocument : RecordDocumentBase
{
    [FirestoreProperty("source")] public string Source { get; set; } = string.Empty;
}

public sealed class ExpenseDocument : RecordDocumentBase
{
    [FirestoreProperty("expenseKhat")] public string ExpenseKhat { get; set; } = string.Empty;
}

public sealed class ExpectedExpenseDocument : RecordDocumentBase
{
    [FirestoreProperty("expenseKhat")] public string ExpenseKhat { get; set; } = string.Empty;
}
