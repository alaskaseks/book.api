using FluentValidation;
using BookingApi.Api.Models;
using BookingApi.Domain.Exceptions;

namespace BookingApi.Api.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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
                if (context.Response.HasStarted)
                {
                    throw;
                }

                (int Status, string Message, object? Errors) result = ex switch
                {
                    ValidationException v => (StatusCodes.Status400BadRequest, "Validation failed",
                        v.Errors.GroupBy(e => e.PropertyName)
                            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())),
                    AuthenticationFailedException => (StatusCodes.Status401Unauthorized, ex.Message, null),
                    ForbiddenException => (StatusCodes.Status403Forbidden, ex.Message, null),
                    NotFoundException => (StatusCodes.Status404NotFound, ex.Message, null),
                    ConflictException => (StatusCodes.Status409Conflict, ex.Message, null),
                    _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred", null)
                };

                if (result.Status == StatusCodes.Status500InternalServerError)
                {
                    _logger.LogError(ex, "Unhandled exception");
                }

                context.Response.StatusCode = result.Status;
                await context.Response.WriteAsJsonAsync(new ResponseModel<object>
                {
                    StatusCode = result.Status,
                    Message = result.Message,
                    Data = result.Errors
                });
            }
        }
    }
}
