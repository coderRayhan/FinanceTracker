using PersonalFinanceTracker.Application.DTOs;

namespace PersonalFinanceTracker.MAUI.Controls;

/// <summary>Bindable wrapper around the chart drawable. Tap a month to show its values.</summary>
public sealed class IncomeExpenseChartView : GraphicsView
{
    public static readonly BindableProperty PointsProperty = BindableProperty.Create(
        nameof(Points), typeof(IReadOnlyList<MonthlyChartPointDto>), typeof(IncomeExpenseChartView),
        Array.Empty<MonthlyChartPointDto>(),
        propertyChanged: (b, _, n) => ((IncomeExpenseChartView)b).Refresh(points: (IReadOnlyList<MonthlyChartPointDto>?)n));

    public static readonly BindableProperty SelectedMonthProperty = BindableProperty.Create(
        nameof(SelectedMonth), typeof(int), typeof(IncomeExpenseChartView), 0, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => ((IncomeExpenseChartView)b).Refresh(month: (int)n));

    private readonly IncomeExpenseChartDrawable _drawable = new();

    public IncomeExpenseChartView()
    {
        Drawable = _drawable;
        HeightRequest = 200;
        SemanticProperties.SetDescription(
            this,
            "Income versus expenses by month. Tap a month for its values."
        );
        StartInteraction += (_, e) =>
        {
            var touch = e.Touches.FirstOrDefault();
            var month = _drawable.HitTest(touch.X);
            if (month != 0) SelectedMonth = month;
        };
    }

    public IReadOnlyList<MonthlyChartPointDto> Points
    {
        get => (IReadOnlyList<MonthlyChartPointDto>)GetValue(PointsProperty);
        set => SetValue(PointsProperty, value);
    }

    public int SelectedMonth
    {
        get => (int)GetValue(SelectedMonthProperty);
        set => SetValue(SelectedMonthProperty, value);
    }

    private void Refresh(IReadOnlyList<MonthlyChartPointDto>? points = null, int? month = null)
    {
        if (points is not null) _drawable.Points = points;
        if (month is not null) _drawable.SelectedMonth = month.Value;
        Invalidate();
    }
}
