using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Application.Contracts.Exceptions;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Middlewares;

public class ExceptionHandlingMiddleware(RequestDelegate next)
{
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            context.Response.ContentType = "application/json";
            
            var response = exception switch
            {
                FluentValidation.ValidationException validationEx => new
                {
                    error = string.Join("\n", validationEx.Errors.Select(e => e.ErrorMessage))
                },
                _ => new
                {
                    error = exception.Message
                }
            };
            
            context.Response.StatusCode = exception switch
            {
                ConflictException => StatusCodes.Status409Conflict,
                KeyNotFoundException => StatusCodes.Status404NotFound,
                ValidationException => StatusCodes.Status400BadRequest,
                FluentValidation.ValidationException => StatusCodes.Status400BadRequest,
            };
            
            var json = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(json);
        }
    }
}