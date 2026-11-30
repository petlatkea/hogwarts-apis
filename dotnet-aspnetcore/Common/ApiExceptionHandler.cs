using Microsoft.AspNetCore.Diagnostics;
using Npgsql;

namespace Hogwarts.Api.Common;

/// <summary>
/// Translates known exceptions into RFC 9457 problem+json responses.
/// Anything not handled here falls through to the default 500 handling.
/// </summary>
public sealed class ApiExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, detail) = exception switch
        {
            PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation } => (
                StatusCodes.Status409Conflict,
                "The operation violates a database constraint (a referenced entity does not exist, " +
                "or the entity is still in use)."),

            // Malformed JSON, missing required properties, unparsable route values.
            BadHttpRequestException bad => (bad.StatusCode, bad.Message),

            _ => (0, string.Empty),
        };

        if (status == 0)
        {
            return false;
        }

        httpContext.Response.StatusCode = status;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = { Status = status, Detail = detail },
        });
    }
}
