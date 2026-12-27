namespace PersonalFinanceTracker.Infrastructure.Firebase;

/// <summary>Single source of truth for Firestore collection paths. Everything lives under users/{uid}.</summary>
public static class FirestorePaths
{
    public const string Users = "users";
    public const string Income = "income";
    public const string Expenses = "expenses";
    public const string ExpectedExpenses = "expectedExpenses";
    public const string Recurring = "recurring";

    public static string UserDoc(string uid) => $"{Users}/{uid}";
    public static string IncomeCollection(string uid) => $"{Users}/{uid}/{Income}";
    public static string ExpensesCollection(string uid) => $"{Users}/{uid}/{Expenses}";
    public static string ExpectedExpensesCollection(string uid) => $"{Users}/{uid}/{ExpectedExpenses}";
    public static string RecurringCollection(string uid) => $"{Users}/{uid}/{Recurring}";
}