namespace MyWebStore.Middleware;

public class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    // This method is called for each HTTP request and is responsible for catching any unhandled exceptions that occur during the processing of the request.
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);

            if (context.Response.HasStarted)// If the response has already started, we can't modify it, so we just rethrow the exception.
            {
                throw;
            }

            if (context.Request.Path.StartsWithSegments("/Home/Error"))// If the error occurs while trying to display the error page, we avoid an infinite loop by returning a simple error message.
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsync("An unexpected error occurred.");
                return;
            }
            context.Response.Clear();
            context.Response.Redirect("/Home/Error");
        }
    }
}
