using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PersonalFinanceTracker.MAUI.ViewModels;

/// <summary>One legend row under the donut. Tapping it highlights the matching slice.</summary>
public sealed partial class BreakdownItemViewModel : ObservableObject
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(RowBackground))] private bool _isSelected;

    public BreakdownItemViewModel(string label, string amountText, string percentText, Color color, Action select)
    {
        Label = label;
        AmountText = amountText;
        PercentText = percentText;
        Color = color;
        SelectCommand = new RelayCommand(select);
    }

    public string Label { get; }
    public string AmountText { get; }
    public string PercentText { get; }
    public Color Color { get; }
    public IRelayCommand SelectCommand { get; }

    public Color RowBackground => IsSelected ? Color.FromArgb("#EFF6FF") : Colors.Transparent;
}
