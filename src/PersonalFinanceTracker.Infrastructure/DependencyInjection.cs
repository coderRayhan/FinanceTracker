using Microsoft.Extensions.DependencyInjection;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Domain.Interfaces;
using PersonalFinanceTracker.Infrastructure.Authentication;
using PersonalFinanceTracker.Infrastructure.Repositories;
using Plugin.Firebase.Auth;
using Plugin.Firebase.Firestore;

namespace PersonalFinanceTracker.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registers Firebase SDK singletons. Native initialisation happens in the MAUI host (see FirebaseBootstrap).</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton(_ => CrossFirebaseAuth.Current);
        services.AddSingleton(_ => CrossFirebaseFirestore.Current);

        // One instance serves both abstractions.
        services.AddSingleton<FirebaseAuthService>();
        services.AddSingleton<IAuthService>(sp => sp.GetRequiredService<FirebaseAuthService>());
        services.AddSingleton<ICurrentUserProvider>(sp => sp.GetRequiredService<FirebaseAuthService>());

        services.AddSingleton<IIncomeRepository, FirestoreIncomeRepository>();
        services.AddSingleton<IExpenseRepository, FirestoreExpenseRepository>();
        services.AddSingleton<IExpectedExpenseRepository, FirestoreExpectedExpenseRepository>();
        services.AddSingleton<IRecurringRepository, FirestoreRecurringRepository>();
        return services;
    }
}