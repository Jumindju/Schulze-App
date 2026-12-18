using Application;
using Carter;
using Infrastructure;
using Infrastructure.Migrations;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCarter();

builder.Services.AddHttpContextAccessor();

builder.AddInfrastructureServices();
builder.AddApplicationServices();

builder.Services.AddSingleton<DatabaseInitializer>();

var app = builder.Build();

var databaseInitializer = app.Services.GetRequiredService<DatabaseInitializer>();
databaseInitializer.Initialize();

app.MapCarter();
await app.RunAsync();
