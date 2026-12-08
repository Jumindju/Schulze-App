using Carter;
using Domain.Abstractions.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Endpoints;

public class TimeEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/time", async ([FromServices] ITimeService timeService) =>
        {
            var time = await timeService.GetDateTimeAsync();

            return Results.Ok($"Current time is: {time:O}");
        });
    }
}
