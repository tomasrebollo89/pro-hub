using FluentValidation;

namespace ProHub.API.ExceptionHandling;

public static class ExceptionHandler
{
    public static IResult HandleException(Exception ex, HttpContext context, IHostEnvironment env)
        {
            if (ex is KeyNotFoundException)
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                return Results.NotFound(new
                {
                    type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                    title = "Not Found",
                    status = 404,
                    detail = ex.Message
                });
            }

            if (ex is ValidationException exception)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                return Results.BadRequest(new
                {
                    type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                    title = "Validation Failed",
                    status = 400,
                    detail = ex.Message,
                    extensions = new
                    {
                        errors = exception.Errors
                    }
                });
            }

            // Return standard response
            return Results.Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Internal Server Error",
                detail: env.IsDevelopment() ? ex?.Message : null);
        }
}