using Sharedkernel.Common.Models.Shaparaks;
using Sharedkernel.Common.Models.TopUps;

namespace Sharedkernel.Common.Commands;

public class InitTopUpServiceCommand(TopUpSreviceModel SwitchRequest, ShaparakConfirmResponse ConfirmResponse)
{
    public TopUpSreviceModel SwitchRequest { get; } = SwitchRequest;
    public ShaparakConfirmResponse ConfirmResponse { get; } = ConfirmResponse;
}
