using PersonalFinanceTracker.Domain.Models;

namespace PersonalFinanceTracker.Application.DTOs;

/// <summary>NextDue is the next month an entry will be generated for.</summary>
public sealed record RecurringDto(string Id, RecurringKind Kind, string Label, decimal Amount, Period NextDue);
