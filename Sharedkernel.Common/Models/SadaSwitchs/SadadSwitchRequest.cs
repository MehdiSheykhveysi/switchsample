using Sharedkernel.Common.Enums;
using System.Text.Json.Serialization;

namespace Sharedkernel.Common.Models.SadaSwitchs;

public abstract class SadadSwitchRequest(string RequestId, CancellationToken cancellationToken) : ISadadSwitchRequest
{
    public string RequestId { get; } = RequestId;

    [JsonIgnore]
    public CancellationToken CancellationToken { get; } = cancellationToken;
    public ServiceType ServiceType { get; set; }
}