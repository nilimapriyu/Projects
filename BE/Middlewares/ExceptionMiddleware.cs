using System.Net;
using System.Text.Json;

namespace BE.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Request ko aage controllers tak jaane dega
            await _next(context);
        }
        catch (Exception ex)
        {
            // Agar code me kahin bhi crash hua, toh yaha catch hoga aur log file me likha jayega
            _logger.LogError(ex, "Unhandled Exception occurred on {Method} {Path}", 
                context.Request.Method, context.Request.Path);

            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var response = new
        {
            statusCode = context.Response.StatusCode,
            message = "An unexpected error occurred. Please try again later.",
            // Development me exact error message dikhega taaki debug aasan ho
            detail = _env.IsDevelopment() ? exception.Message : null
        };

        var json = JsonSerializer.Serialize(response);
        await context.Response.WriteAsync(json);
    }
}