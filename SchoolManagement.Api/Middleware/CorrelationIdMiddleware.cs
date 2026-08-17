using System.Security.Cryptography;

namespace SchoolManagement.Api.Middleware;

public class CorrelationIdMiddleware(
    RequestDelegate next)
{
    private const string HeaderName = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = GenerateCorrelationId();

        context.Items[HeaderName] = correlationId;

        context.Response.Headers[HeaderName] = correlationId;

        await next(context);
    }

    private static string GenerateCorrelationId()
    {
        return RandomNumberGenerator
            .GetInt32(100000, 1000000)
            .ToString();
    }
}