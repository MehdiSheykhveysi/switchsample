using MassTransit;
using Sharedkernel.Common.Commands;
using Sharedkernel.Common.Contracts;
using Sharedkernel.Common.Models.TopUps;
using TopUpService.Domain.Contract;

namespace TopUpService.ApplicationService.Handlers.TopUps;

public class InitTopUpServiceHandler(ITopUpSrviceProvider topUpSrviceProvider, IPublishEndpoint queue) : IConsumer<InitTopUpServiceCommand>, ILoggedConsumer
{
    public async Task Consume(ConsumeContext<InitTopUpServiceCommand> context)
    {
        var data = context.Message;

        var result = await topUpSrviceProvider.UrgentChargeService(new Domain.Models.UrgentChargeModel
        {
            ChargeAmount = data.SwitchRequest.UrgentChargeAmount,
            PhoneNumber = data.SwitchRequest.PhoneNumber
        });
        if (!result.IsSuccess)
        {
            throw new InvalidOperationException(result.Message);
        }

        if (result.IsSuccess)
            await queue.Publish(new TopUpConfirmServiceModel(data.SwitchRequest, data.ConfirmResponse));
    }
}
