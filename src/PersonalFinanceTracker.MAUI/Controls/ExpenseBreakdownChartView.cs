namespace PersonalFinanceTracker.MAUI.Controls;

/// <summary>Bindable donut chart. Tap a slice to highlight it; tap it again (or the middle) to clear.</summary>
public sealed class ExpenseBreakdownChartView : GraphicsView
{
    public static readonly BindableProperty SlicesProperty = BindableProperty.Create(
        nameof(Slices), typeof(IReadOnlyList<BreakdownSlice>), typeof(ExpenseBreakdownChartView),
        Array.Empty<BreakdownSlice>(),
        propertyChanged: (b, _, n) => ((ExpenseBreakdownChartView)b).Refresh(slices: (IReadOnlyList<BreakdownSlice>?)n));

    public static readonly BindableProperty SelectedIndexProperty = BindableProperty.Create(
        nameof(SelectedIndex), typeof(int), typeof(ExpenseBreakdownChartView), -1, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => ((ExpenseBreakdownChartView)b).Refresh(index: (int)n));

    private readonly ExpenseBreakdownDrawable _drawable = new();

    public ExpenseBreakdownChartView()
    {
        Drawable = _drawable;
        HeightRequest = 200;
        SemanticProperties.SetDescription(this, "Spending by category. Tap a slice for its amount.");
        StartInteraction += (_, e) =>
        {
            var touch = e.Touches.FirstOrDefault();
            var hit = _drawable.HitTest(touch.X, touch.Y);
            SelectedIndex = hit == SelectedIndex ? -1 : hit;
        };
    }

    public IReadOnlyList<BreakdownSlice> Slices
    {
        get => (IReadOnlyList<BreakdownSlice>)GetValue(SlicesProperty);
        set => SetValue(SlicesProperty, value);
    }

    public int SelectedIndex
    {
        get => (int)GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    private void Refresh(IReadOnlyList<BreakdownSlice>? slices = null, int? index = null)
    {
        if (slices is not null) _drawable.Slices = slices;
        if (index is not null) _drawable.SelectedIndex = index.Value;
        Invalidate();
    }
}
