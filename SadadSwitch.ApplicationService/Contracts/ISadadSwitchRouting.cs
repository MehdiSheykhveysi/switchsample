using Sharedkernel.Common.Models.SadaSwitchs;
using Sharedkernel.Common.Models.Shaparaks;

namespace SadadSwitch.ApplicationService.Contracts;

public interface ISadadSwitchRouting
{
    public ValueTask RouteAsync<TConfirmData>(ISadadSwitchRequest switchRequest, TConfirmData shaparakConfirmData, CancellationToken cancellationToken) where TConfirmData : ShaparakConfirmResponse;
}
