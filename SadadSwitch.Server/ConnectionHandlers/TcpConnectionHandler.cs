using Microsoft.AspNetCore.Connections;
using Microsoft.Extensions.Options;
using SadadSwitch.Domain.Contracts;
using Sharedkernel.Common.Configurations;

namespace SadadSwitch.Server.ConnectionHandlers;

public sealed class TcpConnectionHandler(
    ILogger<TcpConnectionHandler> logger,
    IOptions<ConnectionSetting> options,
    IConnectionManager connectionManager) : ConnectionHandler
{
    private readonly IConnectionManager _connectionManager = connectionManager;
    private readonly ILogger<TcpConnectionHandler> _logger = logger;
    private readonly ConnectionSetting _connectionSetting = options.Value;

    public override async Task OnConnectedAsync(ConnectionContext connection)
    {
        try
        {
            var timoutCancellationTokenSource =
                new CancellationTokenSource(TimeSpan.FromSeconds(_connectionSetting.MCITopUpTimeout));

            var linkedCancellationTokenSource =
                CancellationTokenSource.CreateLinkedTokenSource(connection.ConnectionClosed,
                    timoutCancellationTokenSource.Token);

            _logger.LogInformation("{connectionId} connected", connection.ConnectionId);

            await _connectionManager
                .PoolTheConnectionAsync(connection, linkedCancellationTokenSource.Token);

            await _connectionManager
                .ManageConnectionAsync(connection, linkedCancellationTokenSource.Token);
        }
        catch (Exception ex)
        {
            _logger.LogError("Connection with Id : {connectionId} raised error {error}", connection.ConnectionId, ex);
        }
        finally
        {
            await _connectionManager.CloseTheConnectionAsync(connection.ConnectionId, CancellationToken.None);

            _logger.LogInformation("{connectionId} disconnected", connection.ConnectionId);
        }
    }
}