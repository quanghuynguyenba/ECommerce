namespace API.Middlewares;

public class ExceptionHandlingMiddlewares
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddlewares> _logger;

    public ExceptionHandlingMiddlewares(RequestDelegate next, ILogger<ExceptionHandlingMiddlewares> logger)
    {
        _logger = logger;
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception e)
        {
            //Log the exception type and message
            _logger.LogError($"{e.GetType()}: {e.Message}");

            if (e.InnerException != null)
            {
                _logger.LogError($"{e.InnerException.GetType()}: {e.InnerException.Message}");
            }

            context.Response.StatusCode = 500; //Internal Server Error
            await context.Response.WriteAsJsonAsync(new { Message = e.Message, Type = e.GetType().ToString() });
        }
    }
}

//Extension method used to add the middleware to the HTTP request pipeline.
public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionHandlingMiddlewares>();
    }
}