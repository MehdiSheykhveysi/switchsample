
using System.Text;

namespace SadadSwitch.Domain.Contracts
{
    public interface IDataFormatWriter
    {
        ValueTask<byte[]> WriteSadadSwitchResultAsync(string data, CancellationToken cancellationToken);
        public byte[] WriteSadadSwitchResult(string data) => Encoding.UTF8.GetBytes(data);
    }
}