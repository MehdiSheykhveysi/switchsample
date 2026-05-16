using System.IO.Pipelines;

namespace SadadSwitch.Domain.Models;

public struct ClientConnection(string connectionId, IDuplexPipe connectionTransport)
{
    public string ConnectionId { get; private set; } = connectionId;
    public IDuplexPipe ConnectionTransport { get; private set; } = connectionTransport;
}
