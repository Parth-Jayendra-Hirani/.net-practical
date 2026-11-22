using CampusStudentRecords.Api.Errors;

namespace CampusStudentRecords.Api.Middleware;

public sealed class ApiErrorMiddleware(
    RequestDelegate next, ILogger<ApiErrorMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try { await next(context); }
        catch (DuplicateEnrollmentException error)
        {
            context.Response.StatusCode = StatusCodes.Status409Conflict;
            await context.Response.WriteAsJsonAsync(new
            {
                title = "Duplicate enrollment number",
                status = 409,
                detail = error.Message
            });
        }
        catch (Exception error)
        {
            logger.LogError(error, "An unhandled error occurred.");
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new
            {
                title = "Unexpected server error",
                status = 500,
                detail = "Please check the Visual Studio Output window."
            });
        }
    }
}
