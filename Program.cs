using CampusStudentRecords.Api.Middleware;
using CampusStudentRecords.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add API controllers and the data store to dependency injection.
builder.Services.AddControllers();
builder.Services.AddSingleton<IStudentRepository, JsonStudentRepository>();

var app = builder.Build();

// Order matters: the first middleware wraps everything after it.
app.UseMiddleware<RequestAuditMiddleware>();
app.UseMiddleware<ApiErrorMiddleware>();

// Serve our simple, optional web dashboard at http://localhost:5068/.
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();
app.MapGet("/api/health", () => Results.Ok(new
{
    status = "Healthy",
    application = "Campus Student Records API",
    serverTimeUtc = DateTime.UtcNow
}));

app.Run();
