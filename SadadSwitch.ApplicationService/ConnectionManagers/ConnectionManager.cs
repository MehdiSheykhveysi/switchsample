using MassTransit;
using Microsoft.AspNetCore.Connections;
using SadadSwitch.ApplicationService.Contracts;
using SadadSwitch.Domain.Commands;
using SadadSwitch.Domain.Contracts;
using SadadSwitch.Domain.Models;
using Sharedkernel.Common.Models.SadaSwitchs;
using Sharedkernel.Common.Models.Shaparaks;
using System.Text.Json;

namespace SadadSwitch.ApplicationService.ConnectionManagers;

public sealed class ConnectionManager(
    IConnectionPool connectionContextPool,
    IDataFormatReader dataFormatReader,
    IDataFormatWriter dataFormatWriter,
    ISadadSwitchRouting sadadSwitchRouting,
    IRequestClient<ShaparakConfirmCommand<ISadadSwitchRequest>> _client)
    : IConnectionManager
{
    private readonly IConnectionPool _connectionContextPool = connectionContextPool;
    private readonly IDataFormatReader _dataFormatReader = dataFormatReader;
    private readonly IDataFormatWriter _dataFormatWriter = dataFormatWriter;
    private readonly ISadadSwitchRouting sadadSwitchRouting = sadadSwitchRouting;

    public ValueTask<bool> PoolTheConnectionAsync(ConnectionContext clientConnection,
        CancellationToken cancellationToken) =>
        _connectionContextPool.PoolConnectionAsync(
            new ClientConnection(clientConnection.ConnectionId, clientConnection.Transport), cancellationToken);

    public async ValueTask ManageConnectionAsync(ConnectionContext clientConnection,
        CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            var result = await clientConnection.Transport.Input.ReadAsync(cancellationToken);
            var buffer = result.Buffer;
            if (!buffer.IsEmpty)
                foreach (var segment in buffer)
                {
                    var data = await _dataFormatReader.SadadSwitchReadDataAsync<ISadadSwitchRequest>(segment.Span.ToArray(), cancellationToken);

                    var response = await _client.GetResponse<ShaparakConfirmResponse>(
                                                                        new ShaparakConfirmCommand<ISadadSwitchRequest>(data),
                                                                        cancellationToken,
                                                                        timeout: TimeSpan.FromSeconds(10)
                                                                    );
                    var confirmResponse = response.Message;

                    await sadadSwitchRouting.RouteAsync(data, confirmResponse, cancellationToken);
                }

            clientConnection.Transport.Input.AdvanceTo(buffer.End);

            if (result.IsCompleted)
                break;
        }
    }

    public ValueTask<bool> CloseTheConnectionAsync(string connectionId, CancellationToken cancellationToken) =>
        _connectionContextPool.CloseConnectionAsync(connectionId, cancellationToken);

    public async ValueTask ReturnDataToClientAsync<TResult>(string connectionId, TResult data,
        CancellationToken cancellationToken) where TResult : class, new()
    {
        var client = await _connectionContextPool.GetConnectionAsync(connectionId, cancellationToken);

        if (!cancellationToken.IsCancellationRequested && client.ConnectionTransport is not null)
        {
            var dataAsString = JsonSerializer.Serialize(data);
            var bytesData = await _dataFormatWriter.WriteSadadSwitchResultAsync(dataAsString, cancellationToken);
            await client.ConnectionTransport.Output.WriteAsync(bytesData, cancellationToken);
        }
    }
}