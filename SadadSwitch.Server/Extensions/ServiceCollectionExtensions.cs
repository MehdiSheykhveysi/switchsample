using MassTransit;
using SadadSwitch.ApplicationService.Handlers;
using SadadSwitch.Infrastructure.HandlerFilters;
using TopUpService.ApplicationService.Handlers.TopUps;

namespace SadadSwitch.Server.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBrokerDependecies(this IServiceCollection services)
    {
        services.AddMassTransit(x =>
        {
            x.AddConsumer<ShaparakConfirmHandler>();
            x.AddConsumer<InitTopUpServiceHandler>();

            x.UsingInMemory((context, cfg) =>
            {
                x.UsingInMemory((context, cfg) =>
                {

                    cfg.ReceiveEndpoint("shaparak-queue", e =>
                    {
                        e.ConfigureConsumer<ShaparakConfirmHandler>(context);

                        e.UseMessageRetry(r =>
                        {
                            r.Interval(2, TimeSpan.FromSeconds(5));
                        });
                    });

                    // main queue
                    cfg.ReceiveEndpoint("topup-queue", e =>
                    {
                        e.ConfigureConsumer<InitTopUpServiceHandler>(context);
                        e.UseConsumeFilter<ConditionalLoggingFilter<InitTopUpServiceHandler>>(context);
                        e.UseMessageRetry(r =>
                        {
                            r.Interval(3, TimeSpan.FromSeconds(5));
                        });
                    });

                    cfg.ReceiveEndpoint("topup-confirm-queue", e =>
                    {
                        e.ConfigureConsumer<TopUpConfirmHandler>(context);

                        e.UseMessageRetry(r =>
                        {
                            r.Interval(2, TimeSpan.FromSeconds(5));
                        });
                    });

                    // error queue
                    cfg.ReceiveEndpoint("topup-queue_error", e =>
                    {
                        e.ConfigureConsumer<TopUpErrorHandlers>(context);
                    });

                    cfg.ConfigureEndpoints(context);
                });

            });
        });

        return services;
    }
}
