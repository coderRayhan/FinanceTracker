using PersonalFinanceTracker.MAUI.ViewModels;

namespace PersonalFinanceTracker.MAUI.Views;

public partial class DashboardPage : ContentPage
{
    private readonly DashboardViewModel _viewModel;

    public DashboardPage(DashboardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync(); // year data is cached, so this is cheap unless something changed
    }
}