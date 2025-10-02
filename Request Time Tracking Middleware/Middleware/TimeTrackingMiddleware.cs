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
        var startTime = DateTime.Now;

        await _next(context);

        watch.Stop();

        var elapsedTime = new TimeSpan(watch.ElapsedTicks);
        var endTime = startTime.Add(elapsedTime);
        var url = context.Request.GetDisplayUrl();

        Log.Information("Request to {url} processed in {processingTime} ms; start time: {startTime} - end time: {endTime}", url, elapsedTime.TotalMilliseconds, startTime.ToString("HH:mm:ss:ffffff"), endTime.ToString("HH:mm:ss:ffffff"));
    }
}

public static class TimeTrackingMiddlewareExtensions
{
    public static IApplicationBuilder UseTimeTrackingMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<TimeTrackingMiddleware>();
    }
}
