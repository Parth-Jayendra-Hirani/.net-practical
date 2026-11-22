using System.Diagnostics;

namespace CampusStudentRecords.Api.Middleware;

public sealed class RequestAuditMiddleware(
    RequestDelegate next, ILogger<RequestAuditMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var timer = Stopwatch.StartNew();
        var requestId = Guid.NewGuid().ToString("N")[..10];
        context.Response.Headers["X-Request-Id"] = requestId;

        try { await next(context); }
        finally
        {
            timer.Stop();
            logger.LogInformation(
                "[{RequestId}] {Method} {Path} -> {Status} ({Elapsed} ms)",
                requestId, context.Request.Method, context.Request.Path,
                context.Response.StatusCode, timer.ElapsedMilliseconds);
        }
    }
}
