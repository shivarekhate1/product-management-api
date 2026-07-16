using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Domain.Exceptions;

namespace API.Middleware
{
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var code = StatusCodes.Status500InternalServerError;
            var result = string.Empty;

            switch (exception)
            {
                case ValidationException validationException:
                    code = StatusCodes.Status400BadRequest;
                    result = JsonSerializer.Serialize(new
                    {
                        status = code,
                        title = "Validation Error",
                        errors = validationException.Errors
                    });
                    break;

                case NotFoundException notFoundException:
                    code = StatusCodes.Status404NotFound;
                    result = JsonSerializer.Serialize(new
                    {
                        status = code,
                        title = "Not Found",
                        detail = notFoundException.Message
                    });
                    break;

                case UnauthorizedException unauthorizedException:
                    code = StatusCodes.Status401Unauthorized;
                    result = JsonSerializer.Serialize(new
                    {
                        status = code,
                        title = "Unauthorized",
                        detail = unauthorizedException.Message
                    });
                    break;

                default:
                    result = JsonSerializer.Serialize(new
                    {
                        status = code,
                        title = "Internal Server Error",
                        detail = "An unexpected error occurred on the server."
                    });
                    break;
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = code;

            return context.Response.WriteAsync(result);
        }
    }
}
