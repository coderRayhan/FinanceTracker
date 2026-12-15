using PersonalFinanceTracker.MAUI.ViewModels;

namespace PersonalFinanceTracker.MAUI.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        Appearing += (_, _) => viewModel.Reset();
    }
}
