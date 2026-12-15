using PersonalFinanceTracker.MAUI.ViewModels;

namespace PersonalFinanceTracker.MAUI.Views;

public partial class IncomePage : ContentPage
{
    private readonly IncomeViewModel _viewModel;

    public IncomePage(IncomeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync(); // always show fresh data when the tab is opened
    }
}