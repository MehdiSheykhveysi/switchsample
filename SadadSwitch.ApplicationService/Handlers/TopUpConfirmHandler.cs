using MassTransit;
using SadadSwitch.Domain.Contracts;
using Sharedkernel.Common.Models.TopUps;

namespace SadadSwitch.ApplicationService.Handlers;

public class TopUpConfirmHandler(IConnectionManager connectionManager) : IConsumer<TopUpConfirmServiceModel>
{
    public async Task Consume(ConsumeContext<TopUpConfirmServiceModel> context)
    {
        var data = context.Message;

        await connectionManager.ReturnDataToClientAsync(data.SwitchRequest.RequestId, data.ShaparakConfirmResponse, context.CancellationToken);
    }
}
