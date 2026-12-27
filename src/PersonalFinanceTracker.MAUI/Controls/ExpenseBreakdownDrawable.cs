using PersonalFinanceTracker.MAUI.Helpers;

namespace PersonalFinanceTracker.MAUI.Controls;

/// <summary>One slice of the spending donut.</summary>
public sealed record BreakdownSlice(string Label, decimal Amount, Color Color);

/// <summary>Donut chart of spending by category, drawn with MAUI Graphics (no extra packages).</summary>
public sealed class ExpenseBreakdownDrawable : IDrawable
{
    private static readonly Color CaptionColor = Color.FromArgb("#64748B");
    private static readonly Color ValueColor = Color.FromArgb("#172554");

    private PointF _center;
    private float _outer;
    private float _inner;

    public IReadOnlyList<BreakdownSlice> Slices { get; set; } = Array.Empty<BreakdownSlice>();

    /// <summary>Index of the highlighted slice, or -1 for none (the centre then shows the total).</summary>
    public int SelectedIndex { get; set; } = -1;

    public void Draw(ICanvas canvas, RectF bounds)
    {
        _center = new PointF(bounds.Width / 2f, bounds.Height / 2f);
        _outer = Math.Min(bounds.Width, bounds.Height) / 2f - 8f;
        _inner = _outer * 0.62f;
        var total = Slices.Sum(s => (double)s.Amount);
        if (_outer <= 0 || total <= 0) return;

        // Slices start at 12 o'clock and run clockwise. A one-degree gap separates neighbours.
        var start = -90d;
        var gap = Slices.Count > 1 ? 1d : 0d;
        for (var i = 0; i < Slices.Count; i++)
        {
            var sweep = (double)Slices[i].Amount / total * 360d;
            var outer = i == SelectedIndex ? _outer + 5f : _outer; // the selected slice pops out a little
            canvas.FillColor = Slices[i].Color;
            canvas.FillPath(BuildRing(start + gap / 2, start + sweep - gap / 2, outer, _inner));
            start += sweep;
        }

        DrawCentreText(canvas, total);
    }

    /// <summary>The slice under the touch point, or -1 when the touch is outside the ring.</summary>
    public int HitTest(float x, float y)
    {
        var total = Slices.Sum(s => (double)s.Amount);
        if (total <= 0 || _outer <= 0) return -1;

        var dx = x - _center.X;
        var dy = y - _center.Y;
        var distance = Math.Sqrt(dx * dx + dy * dy);
        if (distance < _inner * 0.8 || distance > _outer + 10) return -1;

        var angle = (Math.Atan2(dy, dx) * 180d / Math.PI + 90d + 360d) % 360d; // 0 = 12 o'clock, clockwise
        var cumulative = 0d;
        for (var i = 0; i < Slices.Count; i++)
        {
            cumulative += (double)Slices[i].Amount / total * 360d;
            if (angle < cumulative) return i;
        }
        return Slices.Count - 1;
    }

    private PathF BuildRing(double startDeg, double endDeg, float outer, float inner)
    {
        var path = new PathF();
        var span = endDeg - startDeg;
        var steps = Math.Max(2, (int)Math.Ceiling(span / 2d)); // a point every ~2 degrees keeps the arc smooth

        for (var k = 0; k <= steps; k++)
        {
            var p = PointOnCircle(outer, startDeg + span * k / steps);
            if (k == 0) path.MoveTo(p); else path.LineTo(p);
        }
        for (var k = steps; k >= 0; k--)
            path.LineTo(PointOnCircle(inner, startDeg + span * k / steps));

        path.Close();
        return path;
    }

    private PointF PointOnCircle(float radius, double degrees)
    {
        var rad = degrees * Math.PI / 180d;
        return new PointF(_center.X + (float)(radius * Math.Cos(rad)), _center.Y + (float)(radius * Math.Sin(rad)));
    }

    private void DrawCentreText(ICanvas canvas, double total)
    {
        var hasSelection = SelectedIndex >= 0 && SelectedIndex < Slices.Count;
        var title = hasSelection ? Slices[SelectedIndex].Label : "Total spent";
        var value = hasSelection ? Slices[SelectedIndex].Amount : (decimal)total;
        var width = _inner * 1.7f;
        var left = _center.X - width / 2f;

        canvas.FontColor = CaptionColor;
        canvas.FontSize = 11;
        canvas.DrawString(title, left, _center.Y - 22, width, 14, HorizontalAlignment.Center, VerticalAlignment.Center);

        canvas.FontColor = ValueColor;
        canvas.FontSize = 16;
        canvas.Font = Microsoft.Maui.Graphics.Font.DefaultBold;
        canvas.DrawString(MoneyFormatter.Format(value), left, _center.Y - 7, width, 20, HorizontalAlignment.Center, VerticalAlignment.Center);
        canvas.Font = Microsoft.Maui.Graphics.Font.Default;

        if (hasSelection)
        {
            var percent = Math.Round((double)Slices[SelectedIndex].Amount / total * 100d);
            canvas.FontColor = CaptionColor;
            canvas.FontSize = 11;
            canvas.DrawString($"{percent:0}% of spending", left, _center.Y + 14, width, 14, HorizontalAlignment.Center, VerticalAlignment.Center);
        }
    }
}
