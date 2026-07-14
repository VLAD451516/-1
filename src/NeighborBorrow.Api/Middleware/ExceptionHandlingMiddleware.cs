using System.Text.Json;
using FluentValidation;

namespace NeighborBorrow.Api.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next)
{
    public async Task Invoke(HttpContext context)
    {
        try { await next(context); }
        catch (Exception ex) { await HandleExceptionAsync(context, ex); }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        var statusCode = exception is ValidationException ? StatusCodes.Status400BadRequest : StatusCodes.Status500InternalServerError;
        
        var response = new
        {
            error = exception.Message,
            details = exception is ValidationException valEx 
                ? valEx.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }) 
                : null
        };

        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}