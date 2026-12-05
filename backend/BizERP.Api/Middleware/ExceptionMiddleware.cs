
namespace BizERP.Api.Middleware;

public class ExceptionMiddleware(
    RequestDelegate next,
    ILogger<ExceptionMiddleware> log)
{
    public async Task Invoke(HttpContext ctx)
    {
        try
        {
            await next(ctx);
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Unhandled request error");

            ctx.Response.StatusCode = ex switch
            {
                UnauthorizedAccessException => 401,
                KeyNotFoundException => 404,
                ArgumentException => 400,
                InvalidOperationException => 409,
                _ => 500
            };

            ctx.Response.ContentType = "application/json";

            await ctx.Response.WriteAsJsonAsync(new
            {
                success = false,
                message = ctx.Response.StatusCode == 500
                    ? "An unexpected error occurred."
                    : ex.Message,
                errors = Array.Empty<string>(),
                timestamp = DateTime.UtcNow
            });
        }
    }
}
