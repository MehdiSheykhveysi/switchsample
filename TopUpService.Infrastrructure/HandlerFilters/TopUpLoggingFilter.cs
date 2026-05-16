using MassTransit;
using TopUpService.Infrastrructure.Storages;

namespace TopUpService.Infrastrructure.HandlerFilters;

public class TopUpLoggingFilter<T>(TopUpDbContext dbContext) : IFilter<ConsumeContext<T>> where T : class
{


    public async Task Send(ConsumeContext<T> context, IPipe<ConsumeContext<T>> next)
    {
        if (context.GetRetryAttempt() == 0)
        {
            var message = context.Message;
            dbContext.TopUpRequests.Add(new Domain.Entities.TopUpRequest(new))
        }

        try
        {
            await next.Send(context);
        }
        catch (Exception ex)
        {
            if (context.GetRetryAttempt() >= 2)
            {
            }

            throw;
        }
    }

    public void Probe(ProbeContext context) { }
}