using System.Globalization;
using PersonalFinanceTracker.Application.DTOs;
using PersonalFinanceTracker.MAUI.Helpers;

namespace PersonalFinanceTracker.MAUI.Controls;

/// <summary>Grouped bar chart (Income vs Expenses, January to December) drawn with MAUI Graphics, no extra packages.</summary>
public sealed class IncomeExpenseChartDrawable : IDrawable
{
    private static readonly Color IncomeColor = Color.FromArgb("#16A34A");
    private static readonly Color ExpenseColor = Color.FromArgb("#DC2626");
    private static readonly Color GridColor = Color.FromArgb("#E2E8F0");
    private static readonly Color AxisText = Color.FromArgb("#64748B");
    private static readonly Color Highlight = Color.FromArgb("#EFF6FF");
    private static readonly Color Navy = Color.FromArgb("#172554");

    private RectF _plot;

    public IReadOnlyList<MonthlyChartPointDto> Points { get; set; } = Array.Empty<MonthlyChartPointDto>();

    /// <summary>1-12 for the highlighted month (its values show in the tooltip), 0 for none.</summary>
    public int SelectedMonth { get; set; }

    public void Draw(ICanvas canvas, RectF bounds)
    {
        const float left = 40, right = 6, top = 6, bottom = 22;
        _plot = new RectF(left, top, bounds.Width - left - right, bounds.Height - top - bottom);
        if (_plot.Width <= 0 || _plot.Height <= 0) return;

        var maxValue = Points.Count == 0 ? 0d : (double)Points.Max(p => Math.Max(p.Income, p.Expenses));
        var step = NiceStep(maxValue);
        var axisMax = step * 4;
        var group = _plot.Width / 12f;

        // Highlight the selected month's column.
        if (SelectedMonth is >= 1 and <= 12)
        {
            canvas.FillColor = Highlight;
            canvas.FillRoundedRectangle(_plot.Left + (SelectedMonth - 1) * group, _plot.Top, group, _plot.Height, 6);
        }

        // Gridlines + y labels.
        canvas.StrokeSize = 1;
        canvas.FontSize = 10;
        canvas.FontColor = AxisText;
        for (var i = 0; i <= 4; i++)
        {
            var y = _plot.Bottom - (float)(i / 4d) * _plot.Height;
            canvas.StrokeColor = GridColor;
            canvas.DrawLine(_plot.Left, y, _plot.Right, y);
            canvas.DrawString(Compact(step * i), 0, y - 7, left - 6, 14,
                HorizontalAlignment.Right, VerticalAlignment.Center);
        }

        // Bars + month letters.
        var barWidth = Math.Min(group * 0.32f, 14f);
        for (var m = 1; m <= 12; m++)
        {
            var point = Points.FirstOrDefault(p => p.Month == m);
            var centre = _plot.Left + (m - 0.5f) * group;

            if (point is not null)
            {
                DrawBar(canvas, centre - barWidth - 1, barWidth, (double)point.Income, axisMax, IncomeColor);
                DrawBar(canvas, centre + 1, barWidth, (double)point.Expenses, axisMax, ExpenseColor);
            }

            var selected = m == SelectedMonth;
            canvas.FontColor = selected ? Navy : AxisText;
            canvas.Font = selected ? Microsoft.Maui.Graphics.Font.DefaultBold : Microsoft.Maui.Graphics.Font.Default;
            canvas.DrawString("JFMAMJJASOND"[m - 1].ToString(), centre - group / 2, _plot.Bottom + 4, group, 14,
                HorizontalAlignment.Center, VerticalAlignment.Center);
        }
        canvas.Font = Microsoft.Maui.Graphics.Font.Default;

        DrawTooltip(canvas, bounds, group);
    }

    /// <summary>Which month (1-12) is under the given x coordinate, or 0 if outside the plot.</summary>
    public int HitTest(float x)
    {
        if (_plot.Width <= 0) return 0;
        var index = (int)Math.Floor((x - _plot.Left) / (_plot.Width / 12f));
        return index is < 0 or > 11 ? 0 : index + 1;
    }

    private void DrawBar(ICanvas canvas, float x, float width, double value, double axisMax, Color color)
    {
        if (value <= 0) return;
        var height = (float)(value / axisMax) * _plot.Height;
        canvas.FillColor = color;
        canvas.FillRoundedRectangle(x, _plot.Bottom - height, width, height, 2);
    }

    private void DrawTooltip(ICanvas canvas, RectF bounds, float group)
    {
        var point = Points.FirstOrDefault(p => p.Month == SelectedMonth);
        if (point is null) return;

        const float w = 124, h = 52;
        var centre = _plot.Left + (SelectedMonth - 0.5f) * group;
        var x = Math.Clamp(centre - w / 2, 0, Math.Max(0, bounds.Width - w));
        var y = _plot.Top + 2;

        canvas.FillColor = Navy;
        canvas.FillRoundedRectangle(x, y, w, h, 8);
        canvas.FontSize = 10;
        canvas.FontColor = Color.FromArgb("#BFDBFE");
        canvas.DrawString(CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(point.Month), x + 10, y + 4, w - 20, 14,
            HorizontalAlignment.Left, VerticalAlignment.Center);
        canvas.FontColor = Colors.White;
        canvas.DrawString($"Income {MoneyFormatter.Format(point.Income)}", x + 10, y + 18, w - 20, 14,
            HorizontalAlignment.Left, VerticalAlignment.Center);
        canvas.DrawString($"Expenses {MoneyFormatter.Format(point.Expenses)}", x + 10, y + 32, w - 20, 14,
            HorizontalAlignment.Left, VerticalAlignment.Center);
    }

    /// <summary>Smallest "round" step (1, 2, 2.5, 5, 10 x 10^n) such that four steps cover the maximum.</summary>
    private static double NiceStep(double maxValue)
    {
        if (maxValue <= 0) return 250;
        var exponent = Math.Pow(10, Math.Floor(Math.Log10(maxValue / 4)));
        foreach (var factor in new[] { 1d, 2d, 2.5d, 5d, 10d })
            if (factor * exponent * 4 >= maxValue) return factor * exponent;
        return 10 * exponent;
    }

    private static string Compact(double v) => v switch
    {
        >= 1_000_000 => (v / 1_000_000).ToString("0.#", CultureInfo.InvariantCulture) + "M",
        >= 1_000 => (v / 1_000).ToString("0.#", CultureInfo.InvariantCulture) + "k",
        _ => v.ToString("0", CultureInfo.InvariantCulture)
    };
}
