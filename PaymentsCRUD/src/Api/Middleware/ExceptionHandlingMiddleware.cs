using System.Net;
using System.Text.Json;
using PaymentsCRUD.src.Shared.Exceptions;

namespace PaymentsCRUD.src.Api.Middleware
{
    public sealed class ExceptionHandlingMiddleware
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
            catch (Exception exception)
            {
                _logger.LogError(exception, "Unhandled exception while processing {Method} {Path}", context.Request.Method, context.Request.Path);

                if (context.Response.HasStarted)
                {
                    throw;
                }

                var statusCode = exception switch
                {
                    ValidationAppException => HttpStatusCode.BadRequest,
                    NotFoundAppException => HttpStatusCode.NotFound,
                    ConflictAppException => HttpStatusCode.Conflict,
                    ArgumentException => HttpStatusCode.BadRequest,
                    _ => HttpStatusCode.InternalServerError
                };

                context.Response.Clear();
                context.Response.StatusCode = (int)statusCode;
                context.Response.ContentType = "application/problem+json";

                var payload = new
                {
                    title = statusCode == HttpStatusCode.InternalServerError
                        ? "An unexpected error occurred."
                        : exception.Message,
                    status = context.Response.StatusCode,
                    traceId = context.TraceIdentifier
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
            }
        }
    }
}
