using FluentValidation;
using MongoDB.Driver;

namespace OrdersMicroservice.API.Middleware;

/// <summary>Captura los errores y responde siempre con el mismo formato.</summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            var errors = ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            await Results.ValidationProblem(errors).ExecuteAsync(context);
        }
        catch (Exception ex) when (ex is MongoException or TimeoutException)
        {
            _logger.LogError(ex, "Error de base de datos");
            await Results.Problem("La base de datos no está disponible.", statusCode: 503).ExecuteAsync(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado");
            await Results.Problem("Ocurrió un error inesperado.", statusCode: 500).ExecuteAsync(context);
        }
    }
}
