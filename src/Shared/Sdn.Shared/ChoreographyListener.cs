using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Sdn.Shared;

public class ChoreographyListener
{
    private readonly WebApplication _app;

    public ChoreographyListener(int port)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls($"http://127.0.0.1:{port}");
        builder.Logging.ClearProviders();

        _app = builder.Build();
        _app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
    }

    public ChoreographyListener MapFireAndForget<T>(string route, Func<T, Task> handler)
    {
        _app.MapPost(route, (T body, CancellationToken ct) =>
        {
            _ = Task.Run(() => handler(body), ct);
            return Results.StatusCode(202);
        });
        return this;
    }

    public ChoreographyListener MapGetSync(string route, Func<HttpRequest, Task<IResult>> handler)
    {
        _app.MapGet(route, handler);
        return this;
    }

    public ChoreographyListener MapPostSync<T>(string route, Func<T, Task<IResult>> handler)
    {
        _app.MapPost(route, handler);
        return this;
    }

    public Task RunAsync(CancellationToken cancellationToken) => _app.RunAsync(cancellationToken);
}
