using SadadSwitch.Domain.Contracts;
using SadadSwitch.Domain.Models;
using System.Collections.Concurrent;

namespace SadadSwitch.Infrastructure.Pools;

public sealed class TcpConnectionPool : IConnectionPool
{
    private static readonly ConcurrentDictionary<string, ClientConnection> LocalConnections = new();

    public ValueTask<ClientConnection> GetConnectionAsync(string connectionId, CancellationToken cancellationToken)
    {
        LocalConnections.TryGetValue(connectionId, out var clientConnection);
        return ValueTask.FromResult(clientConnection);
    }

    public ValueTask<bool> PoolConnectionAsync(ClientConnection client, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(LocalConnections.TryAdd(client.ConnectionId, client));
    }

    public async ValueTask<bool> CloseConnectionAsync(string connectionId, CancellationToken cancellationToken)
    {
        var client = await GetConnectionAsync(connectionId, cancellationToken);

        await client.ConnectionTransport.Output.CompleteAsync();
        await client.ConnectionTransport.Input.CompleteAsync();

        return LocalConnections.TryRemove(client.ConnectionId, out _);
    }
}
