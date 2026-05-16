using MassTransit;
using Microsoft.Extensions.Logging;

namespace SadadSwitch.Infrastructure.HandlerFilters;

public class ConditionalLoggingFilter<T>(ILogger<ConditionalLoggingFilter<T>> logger) : IFilter<ConsumeContext<T>> where T : class
{
    public async Task Send(ConsumeContext<T> context, IPipe<ConsumeContext<T>> next)
    {
        try
        {
            if (context.GetRetryAttempt() == 0)
                logger.LogInformation("Handling {Message}", typeof(T).Name);

            await next.Send(context);
        }
        catch (Exception ex)
        {
            if (context.GetRetryAttempt() == context.GetRetryCount())
            {
                logger.LogError(ex, "Final failure for message: {Id}", context.MessageId);
            }

            throw;
        }
    }

    public void Probe(ProbeContext context) { }
}