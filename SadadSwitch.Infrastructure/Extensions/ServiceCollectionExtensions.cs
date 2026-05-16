using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SadadSwitch.Domain.Contracts;
using SadadSwitch.Infrastructure.Formatters;
using SadadSwitch.Infrastructure.Pools;
using SadadSwitch.Infrastructure.Storagees;

namespace SadadSwitch.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSadadSwitchDB(this IServiceCollection services)
    {
        services.AddDbContext<SadadSwitchDbContext>(options =>
        {
            options.UseInMemoryDatabase("SadadSwitchDb");
        });

        return services;
    }

    public static IServiceCollection AddSadadSwitchInfrastructures(this IServiceCollection services)
    {
        services.AddSingleton<IDataFormatReader, ISOFormatReader>();
        services.AddSingleton<IDataFormatWriter, ISOFormatWriter>();
        services.AddSingleton<IConnectionPool, TcpConnectionPool>();

        return services;
    }
}
