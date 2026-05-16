using Sharedkernel.Common.Models.SadaSwitchs;

namespace Sharedkernel.Common.Models.TopUps;

public class TopUpSreviceModel(string requestId, CancellationToken cancellationToken) : SadadSwitchRequest(requestId, cancellationToken)
{
    public decimal UrgentChargeAmount { get; set; }
    public string PhoneNumber { get; } = string.Empty;
}
