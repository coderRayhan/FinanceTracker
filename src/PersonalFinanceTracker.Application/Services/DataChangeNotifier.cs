using PersonalFinanceTracker.Application.Interfaces;

namespace PersonalFinanceTracker.Application.Services;

public sealed class DataChangeNotifier : IDataChangeNotifier
{
    public event EventHandler? DataChanged;
    public void NotifyChanged() => DataChanged?.Invoke(this, EventArgs.Empty);
}
