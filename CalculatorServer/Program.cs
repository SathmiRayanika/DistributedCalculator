using CalculatorServer.Services;

var builder = WebApplication.CreateBuilder(args);

var serverId = "Server1";
var port = "5001";

for (int i = 0; i < args.Length - 1; i++)
{
    if (args[i] == "--serverId")
        serverId = args[i + 1];
    else if (args[i] == "--port")
        port = args[i + 1];
}

Console.WriteLine($"Starting {serverId} on port {port}");

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(int.Parse(port), listenOptions =>
    {
        listenOptions.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http2;
        listenOptions.UseHttps();
    });
});

builder.Services.AddGrpc();
builder.Services.AddSingleton(new ServerConfig { ServerId = serverId });

var app = builder.Build();

app.MapGrpcService<CalculatorService>();

Console.WriteLine($"✅ {serverId} running on https://localhost:{port}");
Console.WriteLine("Press Ctrl+C to stop the server...\n");

app.Run();