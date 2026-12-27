using Microsoft.Extensions.Logging;
using PersonalFinanceTracker.Application;
using PersonalFinanceTracker.Infrastructure;
using PersonalFinanceTracker.MAUI.Helpers;
using PersonalFinanceTracker.MAUI.ViewModels;
using PersonalFinanceTracker.MAUI.Views;

namespace PersonalFinanceTracker.MAUI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .RegisterFirebase()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("fa-solid-900.ttf", "FASolid");
            });

        // Layers register themselves; the MAUI project only wires up UI.
        builder.Services
            .AddApplication()
            .AddInfrastructure()
            .AddPresentation();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }

    private static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IDialogService, DialogService>();

        services.AddSingleton<ShellViewModel>();
        services.AddSingleton<AppShell>();

        services.AddTransient<LoginViewModel>();
        services.AddTransient<RecurringViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<IncomeViewModel>();
        services.AddTransient<ExpensesViewModel>();

        services.AddTransient<LoginPage>();
        services.AddTransient<RecurringPage>();
        services.AddTransient<DashboardPage>();
        services.AddTransient<IncomePage>();
        services.AddTransient<ExpensesPage>();
        return services;
    }
}