using MassTransit;
using SadadSwitch.ApplicationService.Contracts;
using Sharedkernel.Common.Commands;
using Sharedkernel.Common.Enums;
using Sharedkernel.Common.Models.SadaSwitchs;
using Sharedkernel.Common.Models.Shaparaks;
using Sharedkernel.Common.Models.TopUps;

namespace SadadSwitch.ApplicationService.Routing;

public class SadadSwitchRouting(IPublishEndpoint publishEndpoint) : ISadadSwitchRouting
{
    public async ValueTask RouteAsync<TConfirmData>(ISadadSwitchRequest switchRequest, TConfirmData shaparakConfrmData, CancellationToken cancellationToken) where TConfirmData : ShaparakConfirmResponse
    {
        switch (switchRequest.ServiceType)
        {
            case ServiceType.TOPUP:
                await publishEndpoint.Publish(new InitTopUpServiceCommand((switchRequest as TopUpSreviceModel)!, shaparakConfrmData), cancellationToken);
                break;
            case ServiceType.CHARGE:
                break;
        }
    }
}