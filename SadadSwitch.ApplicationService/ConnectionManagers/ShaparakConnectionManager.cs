using Microsoft.Extensions.Options;
using SadadSwitch.Domain.Contracts;
using Sharedkernel.Common.Configurations;
using Sharedkernel.Common.Models.Shaparaks;
using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Text.Json;

namespace SadadSwitch.ApplicationService.ConnectionManagers;

public interface IShaparakConnectionManager
{
    Task ConnectAsync(CancellationToken cancellationToken);

    Task<TResponse> SendAsync<TRequest, TResponse>(
        TRequest request,
        CancellationToken cancellationToken)
        where TRequest : notnull
        where TResponse : ShaparakResponse;
}

public class ShaparakConnectionManager(
    IDataFormatWriter writer,
    IDataFormatReader reader,
    IOptions<ConnectionSetting> options) : IShaparakConnectionManager
{
    private TcpClient? _client;
    private NetworkStream? _stream;

    private readonly IDataFormatWriter _writer = writer;
    private readonly IDataFormatReader _reader = reader;
    private readonly ConnectionSetting connectionSetting = options.Value;

    private readonly ConcurrentDictionary<string, TaskCompletionSource<byte[]>> _pendingRequests = new();

    private readonly SemaphoreSlim _connectionLock = new(1, 1);

    public async Task ConnectAsync(CancellationToken cancellationToken)
    {
        if (_client is { Connected: true })
            return;

        await _connectionLock.WaitAsync(cancellationToken);
        try
        {
            if (_client is { Connected: true })
                return;

            _client = new TcpClient();
            await _client.ConnectAsync(connectionSetting.ShaparkAddress, connectionSetting.ShaparkPort, cancellationToken);

            _stream = _client.GetStream();

            _ = Task.Run(() => ReceiveLoop(cancellationToken), cancellationToken);
        }
        finally
        {
            _connectionLock.Release();
        }
    }

    public async Task<TResponse> SendAsync<TRequest, TResponse>(TRequest request, CancellationToken cancellationToken)
        where TRequest : notnull
        where TResponse : ShaparakResponse
    {
        await ConnectAsync(cancellationToken);

        var correlationId = Guid.NewGuid().ToString();

        var envelope = new
        {
            CorrelationId = correlationId,
            Payload = request
        };

        var json = JsonSerializer.Serialize(envelope);
        var bytes = await _writer.WriteSadadSwitchResultAsync(json, cancellationToken);

        var tcs = new TaskCompletionSource<byte[]>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        _pendingRequests[correlationId] = tcs;

        await _stream!.WriteAsync(bytes, cancellationToken);

        using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(10));

        await using (timeoutCts.Token.Register(() => tcs.TrySetCanceled()))
        {
            var responseBytes = await tcs.Task;

            var responseJson = await _reader.ShaparakReadDataAsync(responseBytes, cancellationToken);

            return (TResponse)responseJson;
        }
    }

    private async Task ReceiveLoop(CancellationToken cancellationToken)
    {
        var buffer = new byte[4096];

        while (!cancellationToken.IsCancellationRequested)
        {
            var bytesRead = await _stream!.ReadAsync(buffer, cancellationToken);

            if (bytesRead == 0)
                break;

            var data = buffer[..bytesRead];

            var envelope = await _reader.ShaparakReadDataAsync(data, cancellationToken);

            if (envelope is null)
                continue;

            if (_pendingRequests.TryRemove(envelope.CorrelationId, out var tcs))
            {
                tcs.TrySetResult(data);
            }
        }
    }
}
