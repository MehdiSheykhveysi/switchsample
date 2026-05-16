using Sharedkernel.Common.Models.Shaparaks;

namespace Sharedkernel.Common.Models.TopUps;

public class TopUpConfirmServiceModel(TopUpSreviceModel SwitchRequest, ShaparakConfirmResponse ConfirmResponse)
{
    public TopUpSreviceModel SwitchRequest { get; } = SwitchRequest;
    public ShaparakConfirmResponse ShaparakConfirmResponse { get; } = ConfirmResponse;
}
