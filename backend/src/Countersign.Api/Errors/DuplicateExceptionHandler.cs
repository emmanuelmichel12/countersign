using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Countersign.Api.Errors;

public class DuplicateExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var dbError = (exception as DbUpdateException)?.InnerException as PostgresException;

        if (dbError?.SqlState != PostgresErrorCodes.UniqueViolation)
        {
            return false;   // not a duplicate, so let .NET handle it
        }

        context.Response.StatusCode = StatusCodes.Status409Conflict;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Duplicate value",
            Detail = "A record with that value already exists."
        }, cancellationToken);

        return true;        // handled
    }
}