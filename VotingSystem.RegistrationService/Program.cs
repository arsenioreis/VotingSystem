

// using Microsoft.AspNetCore.Server.Kestrel.Core;
// using VotingSystem;

// var builder = WebApplication.CreateBuilder(args);

// Regista gRPC
// builder.Services.AddGrpc();

// var app = builder.Build();

// Mapeia o serviço gRPC
// app.MapGrpcService<VoterRegistrationServiceImpl>();

// Endpoint HTTP simples para veres se está vivo num browser
// app.MapGet("/", () => "Servidor gRPC - Serviço de Registo de Eleitores ativo.");

// app.Run();

using Microsoft.AspNetCore.Server.Kestrel.Core;
using VotingSystem.Registration;

var builder = WebApplication.CreateBuilder(args);

// gRPC → HTTP/2 (h2c) na porta interna 9093
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(9093, listen =>
    {
        listen.Protocols = HttpProtocols.Http2;
    });
});

builder.Services.AddGrpc();

var app = builder.Build();

app.MapGrpcService<VoterRegistrationServiceImpl>();

app.MapGet("/", () => "Voter Registration gRPC Service running");

app.Run();

