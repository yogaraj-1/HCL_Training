using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using StudentManagement.Api.Middleware;

namespace StudentManagement.Tests;

public class ExceptionMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_WhenNextSucceeds_CallsNext()
    {
        var called = false;
        var middleware = new ExceptionMiddleware(
            _ =>
            {
                called = true;
                return Task.CompletedTask;
            },
            NullLogger<ExceptionMiddleware>.Instance);

        await middleware.InvokeAsync(new DefaultHttpContext());

        Assert.True(called);
    }

    [Fact]
    public async Task InvokeAsync_WhenNextThrows_ReturnsInternalServerErrorJson()
    {
        var middleware = new ExceptionMiddleware(
            _ => throw new InvalidOperationException("Test failure"),
            NullLogger<ExceptionMiddleware>.Instance);
        var context = new DefaultHttpContext();
        await using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        Assert.Equal("application/json", context.Response.ContentType);
        responseBody.Position = 0;
        var body = await new StreamReader(responseBody, Encoding.UTF8).ReadToEndAsync();
        Assert.Contains("internal server error", body, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("500", body);
    }
}
