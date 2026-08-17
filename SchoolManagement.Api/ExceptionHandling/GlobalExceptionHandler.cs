using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Application.Common.Exceptions;
using FluentValidation;

namespace SchoolManagement.Api.ExceptionHandling;

public class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var correlationId =
            httpContext.Items["X-Correlation-Id"]?.ToString()
            ?? httpContext.TraceIdentifier;

        // Always include correlation ID in response header
        httpContext.Response.Headers["X-Correlation-Id"] =
            correlationId;


            //Validation exception

            if (exception is ValidationException validationException)
{
    logger.LogWarning(
        validationException,
        "Validation failed. CorrelationId: {CorrelationId}",
        correlationId);

    httpContext.Response.StatusCode =
        StatusCodes.Status400BadRequest;

    var errors = validationException.Errors
        .GroupBy(error => error.PropertyName)
        .ToDictionary(
            group => group.Key,
            group => group
                .Select(error => error.ErrorMessage)
                .ToArray());

    var problemDetails = new ValidationProblemDetails(errors)
    {
        Status = StatusCodes.Status400BadRequest,
        Title = "Validation failed.",
        Detail = "One or more validation errors occurred.",
        Instance = httpContext.Request.Path
    };

    problemDetails.Extensions["correlationId"] =
        correlationId;

    await httpContext.Response.WriteAsJsonAsync(
        problemDetails,
        cancellationToken);

    return true;
}


      
        // Duplicate Student
        

        if (exception is DuplicateStudentException)
        {
            logger.LogWarning(
                exception,
                "Duplicate student request. CorrelationId: {CorrelationId}",
                correlationId);

            httpContext.Response.StatusCode =
                StatusCodes.Status409Conflict;

            var problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Duplicate student.",
                Detail = exception.Message,
                Instance = httpContext.Request.Path
            };

            problemDetails.Extensions["correlationId"] =
                correlationId;

            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                cancellationToken);

            return true;
        }


      
        // Student Concurrency Conflict
        

        if (exception is StudentConcurrencyException)
        {
            logger.LogWarning(
                exception,
                "Student concurrency conflict. CorrelationId: {CorrelationId}",
                correlationId);

            httpContext.Response.StatusCode =
                StatusCodes.Status409Conflict;

            var problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Concurrency conflict.",
                Detail = exception.Message,
                Instance = httpContext.Request.Path
            };

            problemDetails.Extensions["correlationId"] =
                correlationId;

            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                cancellationToken);

            return true;
        }


        
        // Unexpected Exception
       

        logger.LogError(
            exception,
            "Unhandled exception. CorrelationId: {CorrelationId}",
            correlationId);

        httpContext.Response.StatusCode =
            StatusCodes.Status500InternalServerError;

        var errorDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "An unexpected error occurred.",
            Detail =
                "An unexpected error occurred while processing your request.",
            Instance = httpContext.Request.Path
        };

        errorDetails.Extensions["correlationId"] =
            correlationId;

        await httpContext.Response.WriteAsJsonAsync(
            errorDetails,
            cancellationToken);

        return true;
    }
}