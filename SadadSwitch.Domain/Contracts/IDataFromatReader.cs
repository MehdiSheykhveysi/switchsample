using Sharedkernel.Common.Models.SadaSwitchs;
using Sharedkernel.Common.Models.Shaparaks;

namespace SadadSwitch.Domain.Contracts;

public interface IDataFormatReader
{
    ValueTask<TInputData> SadadSwitchReadDataAsync<TInputData>(byte[] buffer, CancellationToken cancellationToken) where TInputData : ISadadSwitchRequest;
    ValueTask<ShaparakResponse> ShaparakReadDataAsync(byte[] buffer, CancellationToken cancellationToken);
    TInputData SadadSwitchReadData<TInputData>(byte[] buffer) where TInputData : ISadadSwitchRequest;
}