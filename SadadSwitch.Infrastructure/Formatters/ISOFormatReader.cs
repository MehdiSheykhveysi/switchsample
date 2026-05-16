using SadadSwitch.Domain.Contracts;
using Sharedkernel.Common.Models.SadaSwitchs;
using Sharedkernel.Common.Models.Shaparaks;
using System.Text;
using System.Text.Json;

namespace SadadSwitch.Infrastructure.Formatters;

public sealed class ISOFormatReader : IDataFormatReader
{
    public ValueTask<TSadadSwitchRequest> SadadSwitchReadDataAsync<TSadadSwitchRequest>(byte[] buffer, CancellationToken cancellationToken) where TSadadSwitchRequest : ISadadSwitchRequest
        => ValueTask.FromResult(JsonSerializer.Deserialize<TSadadSwitchRequest>(Encoding.UTF8.GetString(buffer))!);

    public TSadadSwitchRequest SadadSwitchReadData<TSadadSwitchRequest>(byte[] buffer) where TSadadSwitchRequest : ISadadSwitchRequest
        => JsonSerializer.Deserialize<TSadadSwitchRequest>(Encoding.UTF8.GetString(buffer))!;

    public ValueTask<ShaparakResponse> ShaparakReadDataAsync(byte[] buffer, CancellationToken cancellationToken)
        => ValueTask.FromResult(JsonSerializer.Deserialize<ShaparakResponse>(Encoding.UTF8.GetString(buffer)))!;
}