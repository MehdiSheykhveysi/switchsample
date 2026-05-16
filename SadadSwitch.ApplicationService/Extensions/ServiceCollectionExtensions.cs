using Microsoft.Extensions.DependencyInjection;
using SadadSwitch.ApplicationService.ConnectionManagers;
using SadadSwitch.ApplicationService.Contracts;
using SadadSwitch.ApplicationService.Routing;
using SadadSwitch.Domain.Contracts;

namespace SadadSwitch.ApplicationService.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSadadSwitchApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<IConnectionManager, ConnectionManager>();
        services.AddSingleton<ISadadSwitchRouting, SadadSwitchRouting>();

        return services;
    }
}
