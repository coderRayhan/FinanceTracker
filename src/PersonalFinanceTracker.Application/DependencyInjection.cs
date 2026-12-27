using Microsoft.Extensions.DependencyInjection;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Application.Services;

namespace PersonalFinanceTracker.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IDataChangeNotifier, DataChangeNotifier>();

        services.AddSingleton<IIncomeService, IncomeService>();
        services.AddSingleton<IExpenseService, ExpenseService>();
        services.AddSingleton<IExpectedExpenseService, ExpectedExpenseService>();
        services.AddSingleton<IDashboardService, DashboardService>();
        services.AddSingleton<IRecurringService, RecurringService>();
        return services;
    }
}