using System.Text.Json;
using Dapr.Actors;
using Dapr.Actors.Client;
using Dapr.Actors.Runtime;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.PropertyNameCaseInsensitive = true;
});

// Add Dapr Actors
builder.Services.AddActors(options => options.Actors.RegisterActor<CounterActor>());

var app = builder.Build();

app.MapActorsHandlers();

// Health check endpoint - verifies the service is running
app.MapGet("/", () =>
{
    var healthMessage = "Health check passed. Everything is running smoothly!";
    app.Logger.LogInformation("Health check result: {Message}", healthMessage);
    return Results.Ok(new { message = healthMessage });
});

app.MapGet(
    "/count/{id}",
    async (string id) =>
    {
        var proxy = ActorProxy.Create<ICounterActor>(new ActorId(id), nameof(CounterActor));
        var count = await proxy.GetCountAsync();
        return Results.Ok(new { id, count });
    }
);

app.MapPost(
    "/count/{id}/increment",
    async (string id) =>
    {
        var proxy = ActorProxy.Create<ICounterActor>(new ActorId(id), nameof(CounterActor));
        var count = await proxy.IncrementAsync();
        return Results.Ok(new { id, count });
    }
);

app.Run();

public interface ICounterActor : IActor
{
    Task<int> GetCountAsync();
    Task<int> IncrementAsync();
}

public class CounterActor(ActorHost host) : Actor(host), ICounterActor
{
    private const string CountStateName = "count";

    public Task<int> GetCountAsync() => StateManager.GetOrAddStateAsync(CountStateName, 0);

    public async Task<int> IncrementAsync()
    {
        var count = await StateManager.GetOrAddStateAsync(CountStateName, 0);
        count++;
        await StateManager.SetStateAsync(CountStateName, count);
        return count;
    }
}
