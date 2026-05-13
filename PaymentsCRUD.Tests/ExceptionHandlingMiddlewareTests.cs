using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using PaymentsCRUD.src.Api.Middleware;
using PaymentsCRUD.src.Shared.Exceptions;

namespace PaymentsCRUD.Tests;

public class ExceptionHandlingMiddlewareTests
{
    [Theory]
    [InlineData(typeof(ValidationAppException), 400)]
    [InlineData(typeof(NotFoundAppException), 404)]
    [InlineData(typeof(ConflictAppException), 409)]
    public async Task Middleware_MapsKnownExceptions_ToExpectedStatus(Type exceptionType, int statusCode)
    {
        var context = new DefaultHttpContext();
        var middleware = new ExceptionHandlingMiddleware(_ => throw CreateException(exceptionType), NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.Equal(statusCode, context.Response.StatusCode);
    }

    [Fact]
    public async Task Middleware_MapsUnexpectedException_To500()
    {
        var context = new DefaultHttpContext();
        var middleware = new ExceptionHandlingMiddleware(_ => throw new InvalidOperationException("boom"), NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
    }

    private static Exception CreateException(Type exceptionType)
        => (Exception)Activator.CreateInstance(exceptionType, "test message")!;
}
