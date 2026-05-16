using Microsoft.AspNetCore.Connections;

namespace SadadSwitch.Domain.Contracts;

public interface IConnectionManager
{
    ValueTask<bool> PoolTheConnectionAsync(ConnectionContext clientConnection, CancellationToken cancellationToken);
    ValueTask ManageConnectionAsync(ConnectionContext clientConnection, CancellationToken cancellationToken);
    ValueTask<bool> CloseTheConnectionAsync(string connectionId, CancellationToken cancellationToken);
    ValueTask ReturnDataToClientAsync<TResult>(string connectionId, TResult data, CancellationToken cancellationToken) where TResult : class, new();
}