using Microsoft.AspNetCore.Connections;
using SadadSwitch.ApplicationService.Extensions;
using SadadSwitch.Infrastructure.Extensions;
using SadadSwitch.Server.ConnectionHandlers;
using SadadSwitch.Server.Extensions;
using System.Net;
using TopUpService.Infrastrructure.Extensions;

var builder =
    WebApplication
        .CreateSlimBuilder();
builder
    .WebHost
    .UseKestrelCore()
    .ConfigureKestrel(options =>
    {
        options.Listen(IPAddress.Loopback, 8007, configure =>
            configure
                .UseConnectionHandler<TcpConnectionHandler>());
    }).ConfigureLogging(c =>
    {
        c.ClearProviders();
        c.AddConsole();
    });

builder
    .Services
    .AddBrokerDependecies();

builder
    .Services
    .AddTopUpServiceDB()
    .AddTopUpInfrastructures();

builder
    .Services
    .AddSadadSwitchDB()
    .AddSadadSwitchApplicationServices()
    .AddSadadSwitchInfrastructures();

await builder
        .Build()
        .RunAsync();