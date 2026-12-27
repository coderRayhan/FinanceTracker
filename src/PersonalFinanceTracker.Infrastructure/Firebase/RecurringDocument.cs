using Plugin.Firebase.Firestore;

namespace PersonalFinanceTracker.Infrastructure.Firebase;

public sealed class RecurringDocument
{
    [FirestoreProperty("id")] public string Id { get; set; } = string.Empty;
    [FirestoreProperty("kind")] public string Kind { get; set; } = string.Empty; // Income | Expense | ExpectedExpense
    [FirestoreProperty("label")] public string Label { get; set; } = string.Empty;
    [FirestoreProperty("amountMinor")] public long AmountMinor { get; set; }
    [FirestoreProperty("lastYear")] public int LastYear { get; set; }
    [FirestoreProperty("lastMonth")] public int LastMonth { get; set; }
    [FirestoreProperty("createdAt")] public DateTimeOffset CreatedAt { get; set; }
    [FirestoreProperty("updatedAt")] public DateTimeOffset UpdatedAt { get; set; }
}
