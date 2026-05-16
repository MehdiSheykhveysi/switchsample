using SadadSwitch.Domain.Models;

namespace SadadSwitch.Domain.Contracts;

public interface IConnectionPool
{
    ValueTask<ClientConnection> GetConnectionAsync(string connectionId, CancellationToken cancellationToken);
    ValueTask<bool> PoolConnectionAsync(ClientConnection client, CancellationToken cancellationToken);
    ValueTask<bool> CloseConnectionAsync(string connectionId, CancellationToken cancellationToken);
}