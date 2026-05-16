using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TopUpService.Domain.Contract;
using TopUpService.Infrastrructure.Storages;
using TopUpService.Infrastrructure.TopUpServiceProviders;

namespace TopUpService.Infrastrructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTopUpServiceDB(this IServiceCollection services)
    {
        services.AddDbContext<TopUpDbContext>(options =>
        {
            options.UseInMemoryDatabase("TopUpDB");
        });

        return services;
    }

    public static IServiceCollection AddTopUpInfrastructures(this IServiceCollection services)
    {
        services.AddScoped<ITopUpSrviceProvider, MCIServiceProvider>();
        return services;
    }
}
