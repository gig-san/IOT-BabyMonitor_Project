using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace BabyMonitor.API.Common.Exceptions;

public class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        IResult result;

        switch (exception)
        {
            case ValidationException validationException:

                var errors = validationException.Errors
                    .GroupBy(x => x.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.ErrorMessage)
                              .ToArray());

                result = Results.ValidationProblem(errors);
                break;

            case NotFoundException:

                result = Results.Problem(
                    statusCode: 404,
                    detail: exception.Message);
                break;

            case BadRequestException:

                result = Results.Problem(
                    statusCode: 400,
                    detail: exception.Message);
                break;

            case ConflictException:

                result = Results.Problem(
                    statusCode: 409,
                    detail: exception.Message);
                break;

            default:

                logger.LogError(exception,
                    "Neočekivana greška.");

                result = Results.Problem(
                    statusCode: 500,
                    detail: "Došlo je do greške na serveru.");
                break;
        }

        await result.ExecuteAsync(httpContext);

        return true;
    }
}