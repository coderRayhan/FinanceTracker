using PersonalFinanceTracker.MAUI.ViewModels;

namespace PersonalFinanceTracker.MAUI.Views;

public partial class DashboardPage : ContentPage
{
    public DashboardPage(DashboardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
