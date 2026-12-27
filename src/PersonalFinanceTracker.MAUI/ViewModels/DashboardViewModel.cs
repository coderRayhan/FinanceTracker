using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersonalFinanceTracker.Application.Common;
using PersonalFinanceTracker.Application.DTOs;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Domain.Models;
using PersonalFinanceTracker.MAUI.Controls;
using PersonalFinanceTracker.MAUI.Helpers;

namespace PersonalFinanceTracker.MAUI.ViewModels;

public sealed partial class DashboardViewModel : BaseViewModel
{
    private static readonly Color Green = Color.FromArgb("#15803D");
    private static readonly Color Red = Color.FromArgb("#DC2626");
    private static readonly Color Navy = Color.FromArgb("#172554");
    private static readonly Color Blue = Color.FromArgb("#3B82F6");
    private static readonly Color OnNavyGreen = Color.FromArgb("#86EFAC");
    private static readonly Color OnNavyRed = Color.FromArgb("#FCA5A5");

    private static readonly Color WarnBackground = Color.FromArgb("#FEF3C7");
    private static readonly Color WarnBorder = Color.FromArgb("#FCD34D");
    private static readonly Color WarnText = Color.FromArgb("#92400E");
    private static readonly Color OverBackground = Color.FromArgb("#FEE2E2");
    private static readonly Color OverBorder = Color.FromArgb("#FCA5A5");
    private static readonly Color OverText = Color.FromArgb("#991B1B");

    // Donut colours; "Other" is always grey. Deliberately not red/green, which already mean expense/income.
    private static readonly Color[] BreakdownPalette =
    {
        Color.FromArgb("#172554"), Color.FromArgb("#3B82F6"), Color.FromArgb("#14B8A6"),
        Color.FromArgb("#F59E0B"), Color.FromArgb("#8B5CF6"), Color.FromArgb("#EC4899")
    };
    private static readonly Color OtherColor = Color.FromArgb("#94A3B8");

    private readonly IDashboardService _dashboard;
    private string? _currentAlertKey;
    private string? _dismissedAlertKey;
    private readonly IRecurringService _recurring;
    private readonly bool _ready;

    // Selection (defaults to the current month and year).
    [ObservableProperty] private int _monthIndex;
    [ObservableProperty] private int _selectedYear;
    [ObservableProperty] private bool _isRefreshing;

    // Month cards.
    [ObservableProperty] private string _netLabel = string.Empty;
    [ObservableProperty] private string _netText = MoneyFormatter.Format(0);
    [ObservableProperty] private string _netStatusText = string.Empty;
    [ObservableProperty] private Color _netStatusColor = OnNavyGreen;
    [ObservableProperty] private string _monthlyIncomeText = MoneyFormatter.Format(0);
    [ObservableProperty] private string _monthlyExpensesText = MoneyFormatter.Format(0);

    // Expected vs actual.
    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasExpectedMissing))] private bool _hasExpected;
    [ObservableProperty] private string _expectedText = MoneyFormatter.Format(0);
    [ObservableProperty] private string _actualText = MoneyFormatter.Format(0);
    [ObservableProperty] private double _expectedProgress;
    [ObservableProperty] private Color _expectedProgressColor = Blue;
    [ObservableProperty] private string _expectedPercentText = string.Empty;
    [ObservableProperty] private string _expectedStatusText = string.Empty;
    [ObservableProperty] private Color _expectedStatusColor = Green;

    // Over-budget banner.
    [ObservableProperty] private bool _hasAlert;
    [ObservableProperty] private string _alertIcon = string.Empty;
    [ObservableProperty] private string _alertTitle = string.Empty;
    [ObservableProperty] private string _alertMessage = string.Empty;
    [ObservableProperty] private string _alertDetails = string.Empty;
    [ObservableProperty] private bool _hasAlertDetails;
    [ObservableProperty] private Color _alertBackground = WarnBackground;
    [ObservableProperty] private Color _alertBorder = WarnBorder;
    [ObservableProperty] private Color _alertTextColor = WarnText;

    // Spending breakdown (donut).
    [ObservableProperty] private string _breakdownTitle = string.Empty;
    [ObservableProperty] private string _breakdownEmptyText = string.Empty;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasBreakdownMissing))] private bool _hasBreakdown;
    [ObservableProperty] private IReadOnlyList<BreakdownSlice> _breakdownSlices = Array.Empty<BreakdownSlice>();
    [ObservableProperty] private IReadOnlyList<BreakdownItemViewModel> _breakdownItems = Array.Empty<BreakdownItemViewModel>();
    [ObservableProperty] private int _breakdownSelectedIndex = -1;

    // Year summary + chart.
    [ObservableProperty] private string _yearTitle = string.Empty;
    [ObservableProperty] private string _yearlyIncomeText = MoneyFormatter.Format(0);
    [ObservableProperty] private string _yearlyExpensesText = MoneyFormatter.Format(0);
    [ObservableProperty] private string _yearlyNetText = MoneyFormatter.Format(0);
    [ObservableProperty] private Color _yearlyNetColor = Navy;
    [ObservableProperty] private string _chartTitle = string.Empty;
    [ObservableProperty] private IReadOnlyList<MonthlyChartPointDto> _chartPoints = Array.Empty<MonthlyChartPointDto>();
    [ObservableProperty] private int _chartMonth;

    public DashboardViewModel(IDashboardService dashboard, IRecurringService recurring, IClock clock)
    {
        _dashboard = dashboard;
        _recurring = recurring;
        var now = clock.UtcNow.ToLocalTime();
        _monthIndex = now.Month - 1;
        _selectedYear = now.Year;
        Years = Enumerable.Range(now.Year - 5, 7).ToList();
        Title = "Dashboard";
        _ready = true;
    }

    public bool HasExpectedMissing => !HasExpected;
    public bool HasBreakdownMissing => !HasBreakdown;

    public IReadOnlyList<string> MonthNames { get; } =
        CultureInfo.InvariantCulture.DateTimeFormat.MonthNames.Take(12).ToArray();

    public IReadOnlyList<int> Years { get; }

    private Period SelectedPeriod => new(SelectedYear, MonthIndex + 1);

    partial void OnMonthIndexChanged(int value)
    {
        if (_ready && value >= 0) _ = LoadAsync();
    }

    partial void OnSelectedYearChanged(int value)
    {
        if (_ready && value > 0) _ = LoadAsync();
    }

    [RelayCommand]
    public Task LoadAsync() => LoadCoreAsync(force: false);

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsRefreshing = true;
        try { await LoadCoreAsync(force: true); }
        finally { IsRefreshing = false; }
    }

    private async Task LoadCoreAsync(bool force)
    {
        var period = SelectedPeriod;
        IsBusy = !IsRefreshing;
        ErrorMessage = null;
        try
        {
            // Best effort and at most once a day: create this month's recurring entries before totals are calculated.
            await _recurring.ApplyDueAsync(force);
            var result = await _dashboard.GetAsync(period, force);
            if (period != SelectedPeriod) return; // selection changed while loading

            if (result.IsFailure) { ErrorMessage = result.Error.Message; return; }
            Apply(result.Value!);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Hides the banner until the situation changes (different month or a worse level).</summary>
    [RelayCommand]
    private void DismissAlert()
    {
        _dismissedAlertKey = _currentAlertKey;
        HasAlert = false;
    }

    private void UpdateAlert(DashboardDto d, string periodText)
    {
        var alert = BudgetAlertEvaluator.Evaluate(d.ExpectedMonthlyExpenses, d.MonthlyExpenses, d.Categories);
        if (alert.Level == BudgetAlertLevel.None)
        {
            _currentAlertKey = null;
            HasAlert = false;
            return;
        }

        _currentAlertKey = $"{d.Period}|{alert.Level}|{alert.CategoryOnly}";
        var over = alert.Level == BudgetAlertLevel.Over;
        var percent = Math.Round(alert.Ratio * 100m);

        AlertIcon = over ? "🚨" : "⚠️";
        AlertBackground = over ? OverBackground : WarnBackground;
        AlertBorder = over ? OverBorder : WarnBorder;
        AlertTextColor = over ? OverText : WarnText;

        if (over)
        {
            AlertTitle = "Over your expected expenses";
            AlertMessage = $"You've spent {MoneyFormatter.Format(alert.OverBy)} more than the " +
                           $"{MoneyFormatter.Format(d.ExpectedMonthlyExpenses)} you expected for {periodText}.";
        }
        else if (alert.CategoryOnly)
        {
            AlertTitle = "Some categories are over budget";
            AlertMessage = $"Your total is on track ({percent:0}% of expected used), but these are above " +
                           $"what you expected for {periodText}.";
        }
        else
        {
            AlertTitle = "Close to your expected limit";
            AlertMessage = $"You've used {percent:0}% of your expected expenses for {periodText}. " +
                           $"{MoneyFormatter.Format(alert.Remaining)} left.";
        }

        AlertDetails = string.Join("  ·  ", alert.OverCategories.Select(c => $"{c.Label} +{MoneyFormatter.Format(c.OverBy)}"));
        HasAlertDetails = AlertDetails.Length > 0;
        HasAlert = _currentAlertKey != _dismissedAlertKey;
    }

    partial void OnBreakdownSelectedIndexChanged(int value)
    {
        for (var i = 0; i < BreakdownItems.Count; i++)
            BreakdownItems[i].IsSelected = i == value;
    }

    private void UpdateBreakdown(DashboardDto d, string periodText)
    {
        var slices = d.Breakdown ?? Array.Empty<BreakdownSliceDto>();
        var total = slices.Sum(s => s.Amount);

        var views = new List<BreakdownSlice>();
        var items = new List<BreakdownItemViewModel>();
        for (var i = 0; i < slices.Count; i++)
        {
            var slice = slices[i];
            var color = slice.Label == ExpenseBreakdownBuilder.OtherLabel
                ? OtherColor
                : BreakdownPalette[i % BreakdownPalette.Length];
            var percent = total > 0 ? slice.Amount / total * 100m : 0m;
            var percentText = percent < 1m ? "<1%" : $"{Math.Round(percent):0}%";
            var index = i;

            views.Add(new BreakdownSlice(slice.Label, slice.Amount, color));
            items.Add(new BreakdownItemViewModel(slice.Label, MoneyFormatter.Format(slice.Amount), percentText, color,
                () => BreakdownSelectedIndex = BreakdownSelectedIndex == index ? -1 : index));
        }

        BreakdownTitle = $"Spending by category · {periodText}";
        BreakdownEmptyText = $"No expenses recorded for {periodText} yet.";
        BreakdownSlices = views;
        BreakdownItems = items;
        BreakdownSelectedIndex = -1;
        HasBreakdown = views.Count > 0;
    }

    private void Apply(DashboardDto d)
    {
        var periodText = $"{MonthNames[d.Period.Month - 1]} {d.Period.Year}";

        NetLabel = $"Net Balance · {periodText}";
        NetText = MoneyFormatter.Format(d.MonthlyNet);
        var positive = d.MonthlyNet >= 0;
        NetStatusText = positive ? "▲ Positive" : "▼ Negative";
        NetStatusColor = positive ? OnNavyGreen : OnNavyRed;
        MonthlyIncomeText = MoneyFormatter.Format(d.MonthlyIncome);
        MonthlyExpensesText = MoneyFormatter.Format(d.MonthlyExpenses);

        HasExpected = d.ExpectedMonthlyExpenses > 0;
        ExpectedText = MoneyFormatter.Format(d.ExpectedMonthlyExpenses);
        ActualText = MoneyFormatter.Format(d.MonthlyExpenses);
        if (HasExpected)
        {
            var ratio = (double)(d.MonthlyExpenses / d.ExpectedMonthlyExpenses);
            var remaining = d.ExpectedMonthlyExpenses - d.MonthlyExpenses;
            ExpectedProgress = Math.Clamp(ratio, 0, 1);
            ExpectedPercentText = $"{Math.Round(ratio * 100):0}% of expected spent";
            ExpectedProgressColor = remaining >= 0 ? Blue : Red;
            ExpectedStatusText = remaining >= 0
                ? $"{MoneyFormatter.Format(remaining)} remaining"
                : $"{MoneyFormatter.Format(-remaining)} over expected";
            ExpectedStatusColor = remaining >= 0 ? Green : Red;
        }

        UpdateAlert(d, periodText);
        UpdateBreakdown(d, periodText);

        YearTitle = $"{d.Period.Year} Summary";
        YearlyIncomeText = MoneyFormatter.Format(d.YearlyIncome);
        YearlyExpensesText = MoneyFormatter.Format(d.YearlyExpenses);
        YearlyNetText = MoneyFormatter.Format(d.YearlyNet);
        YearlyNetColor = d.YearlyNet >= 0 ? Navy : Red;

        ChartTitle = $"Income vs Expenses · {d.Period.Year}";
        ChartPoints = d.Chart;
        ChartMonth = d.Period.Month;
    }
}