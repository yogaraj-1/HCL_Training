using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Middleware;

// Exceptions thrown by services; the middleware below turns them into HTTP responses.
public class NotFoundException(string message) : Exception(message);
public class BadRequestException(string message) : Exception(message);
public class ConflictException(string message) : Exception(message);
public class ForbiddenException(string message) : Exception(message);

/// <summary>
/// Single place that converts exceptions into a JSON body: { "statusCode": 404, "message": "..." }.
/// The Angular app reads the "message" property (see errorMessage() in helpers.ts).
/// </summary>
public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IHostEnvironment env)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            if (context.Response.HasStarted)
            {
                logger.LogError(ex, "Exception after the response had started.");
                throw;
            }

            var (status, message) = Map(ex);

            if (status == HttpStatusCode.InternalServerError)
                logger.LogError(ex, "Unhandled exception on {Method} {Path}", context.Request.Method, context.Request.Path);
            else
                logger.LogWarning("{Status} on {Method} {Path}: {Message}", (int)status, context.Request.Method, context.Request.Path, message);

            context.Response.Clear();
            context.Response.StatusCode = (int)status;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsync(JsonSerializer.Serialize(new { statusCode = (int)status, message }, JsonOptions));
        }
    }

    private (HttpStatusCode, string) Map(Exception ex) => ex switch
    {
        NotFoundException e => (HttpStatusCode.NotFound, e.Message),
        BadRequestException e => (HttpStatusCode.BadRequest, e.Message),
        ConflictException e => (HttpStatusCode.Conflict, e.Message),
        ForbiddenException e => (HttpStatusCode.Forbidden, e.Message),
        UnauthorizedAccessException e => (HttpStatusCode.Unauthorized, e.Message),
        DbUpdateConcurrencyException => (HttpStatusCode.Conflict, "The data was changed by someone else. Please try again."),
        _ => (HttpStatusCode.InternalServerError,
              env.IsDevelopment() ? ex.Message : "An unexpected error occurred. Please try again later.")
    };
}
