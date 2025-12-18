using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace AutoServiceFlow.Execution.Api.ExceptionHandlers;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Exceção não tratada: {Message}", exception.Message);

        int statusCode;
        object response;

        switch (exception)
        {
            case ValidationException validationException:
                statusCode = StatusCodes.Status400BadRequest;
                response = new
                {
                    error = "Erro de validação",
                    details = validationException.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage })
                };
                break;
            case ArgumentException argException:
                statusCode = StatusCodes.Status400BadRequest;
                response = new { error = argException.Message };
                break;
            case InvalidOperationException opException:
                statusCode = StatusCodes.Status400BadRequest;
                response = new { error = opException.Message };
                break;
            default:
                statusCode = StatusCodes.Status500InternalServerError;
                response = new { error = "Ocorreu um erro inesperado" };
                break;
        }

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }
}

