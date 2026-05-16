using MassTransit;
using Sharedkernel.Common.Commands;

namespace TopUpService.ApplicationService.Handlers.TopUps;

public class TopUpErrorHandlers : IConsumer<Fault<InitTopUpServiceCommand>>
{
    public Task Consume(ConsumeContext<Fault<InitTopUpServiceCommand>> context)
    {
        var message = context.Message.Message;

        Console.WriteLine("❌ Message moved to error queue");
        Console.WriteLine($"Phone: {message.SwitchRequest.PhoneNumber}");

        return Task.CompletedTask;
    }
}
