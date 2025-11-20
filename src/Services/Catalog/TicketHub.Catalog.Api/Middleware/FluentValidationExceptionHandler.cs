using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TicketHub.Catalog.Api.Common;

namespace TicketHub.Catalog.Api.Middleware;

internal sealed class FluentValidationExceptionHandler : IExceptionHandler
{
    
    
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not FluentValidation.ValidationException validationException)
        {
            return false;
        }
        
        httpContext.Response.ContentType = "application/problem+json";
        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        var errors = validationException.Errors.Select(e => new { Property = e.PropertyName, Message = e.ErrorMessage });
        var problemDetails = JsonSerializer.Serialize(new ProblemDetails
        {
            Type = exception.GetType().Name,
            Status = StatusCodes.Status400BadRequest,
            Title = "One or more validation errors occurred.",
            Extensions = new Dictionary<string, object?> { { "errors", errors } }
        }, JsonUtils.JsonSerializerWebOptions);

        await httpContext.Response.WriteAsync(problemDetails, cancellationToken);
            
        return true;

    }
}