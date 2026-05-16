using Sharedkernel.Common.Enums;

namespace Sharedkernel.Common.Models.SadaSwitchs;

public interface ISadadSwitchRequest
{
    public string RequestId { get; }
    public ServiceType ServiceType { get; set; }
    public CancellationToken CancellationToken { get; }
}