using Microsoft.AspNetCore.Http.Extensions;
using Serilog;

namespace Request_Time_Tracking_Middleware.Middleware;

public class TimeTrackingMiddleware
{
    private readonly RequestDelegate _next;
    public TimeTrackingMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();

        await _next(context);

        watch.Stop();

        var endTime = new TimeSpan(watch.ElapsedTicks);
        var url = context.Request.GetDisplayUrl();

        Log.Information("Request to {url} processed in {processingTime} ms", url, endTime.TotalMilliseconds);
    }
}

public static class TimeTrackingMiddlewareExtensions
{
    public static IApplicationBuilder UseTimeTrackingMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<TimeTrackingMiddleware>();
    }
}
