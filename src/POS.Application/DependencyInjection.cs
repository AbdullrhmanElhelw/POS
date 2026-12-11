using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using POS.Application.Common.Behaviors;
using POS.Application.Common.Messaging;
using POS.Application.Modules.Inventory.Stock;

namespace POS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMemoryCache();
        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: false);
        services.AddScoped<ISender, Sender>();
        services.AddScoped<StockLedger>();
        services.AddScoped<Modules.Settings.BusinessSettingsProvider>();
        services.AddScoped<Modules.Inventory.IInventorySettings>(sp => sp.GetRequiredService<Modules.Settings.BusinessSettingsProvider>());
        services.AddScoped<Modules.Sales.ISalesSettings>(sp => sp.GetRequiredService<Modules.Settings.BusinessSettingsProvider>());

        foreach (var type in assembly.GetTypes().Where(t => t is { IsAbstract: false, IsInterface: false }))
        {
            foreach (var contract in type.GetInterfaces().Where(IsHandlerContract))
            {
                services.AddScoped(contract, type);
            }
        }

        // Registration order is execution order: the first behavior is the outermost.
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(DomainExceptionBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        return services;
    }

    private static bool IsHandlerContract(Type type) =>
        type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IRequestHandler<,>);
}
