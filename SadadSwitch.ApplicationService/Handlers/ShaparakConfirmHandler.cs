using MassTransit;
using SadadSwitch.ApplicationService.ConnectionManagers;
using SadadSwitch.Domain.Commands;
using Sharedkernel.Common.Models.SadaSwitchs;
using Sharedkernel.Common.Models.Shaparaks;

namespace SadadSwitch.ApplicationService.Handlers;

public class ShaparakConfirmHandler(IShaparakConnectionManager shaparakConnection) : IConsumer<ShaparakConfirmCommand<ISadadSwitchRequest>>
{
    public async Task Consume(ConsumeContext<ShaparakConfirmCommand<ISadadSwitchRequest>> context)
    {
        var response = await shaparakConnection.SendAsync<ISadadSwitchRequest, ShaparakConfirmResponse>(context.Message.Data, context.CancellationToken);

        if (response is null)
            throw new InvalidOperationException("Connect to shaparak failed");

        await context.RespondAsync(response, x =>
        {
            x.CorrelationId = context.CorrelationId;
        });
    }
}
