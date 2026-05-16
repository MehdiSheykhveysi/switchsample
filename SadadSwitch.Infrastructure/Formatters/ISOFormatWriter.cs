using SadadSwitch.Domain.Contracts;
using System.Text;

namespace SadadSwitch.Infrastructure.Formatters;

public class ISOFormatWriter : IDataFormatWriter
{
    public ValueTask<byte[]> WriteSadadSwitchResultAsync(string data, CancellationToken cancellationToken)
            => ValueTask.FromResult(Encoding.UTF8.GetBytes(data));

    public byte[] WriteSadadSwitchResult(string data) => Encoding.UTF8.GetBytes(data);
}