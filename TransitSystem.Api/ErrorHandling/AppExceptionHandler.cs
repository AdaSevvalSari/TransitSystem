using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TransitSystem.Core.Exceptions;

namespace TransitSystem.Api.ErrorHandling;

/// <summary>
/// Servislerden gelen iş kuralı hatalarını rapordaki standart formatta (ProblemDetails) döndürür:
/// { "type": "...", "title": "...", "status": 404, "detail": "..." }
/// </summary>
public class AppExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    public AppExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // Beklenmeyen hatalar (AppException olmayanlar) varsayılan 500 yanıtına bırakılır.
        if (exception is not AppException appException)
            return false;

        var status = appException switch
        {
            NotFoundException => StatusCodes.Status404NotFound,
            ConflictException => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest
        };

        httpContext.Response.StatusCode = status;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Type = appException.Type,
                Title = appException.Title,
                Status = status,
                Detail = appException.Message
            }
        });
    }
}
