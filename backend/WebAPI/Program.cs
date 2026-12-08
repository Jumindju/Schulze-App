using Application;
using Carter;
using Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCarter();

builder.AddInfrastructureServices();
builder.AddApplicationServices();

var app = builder.Build();

app.MapCarter();
await app.RunAsync();
