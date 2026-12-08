using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using StudentManagement.Domain.Exceptions;

namespace StudentManagement.Api.Middleware;

public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
            _logger.LogError(ex, "Unhandled exception processing {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteProblemDetailsAsync(context, ex);
        }
    }

    private static Task WriteProblemDetailsAsync(HttpContext context, Exception ex)
    {
        var (status, title, detail) = ex switch
        {
            DomainException domainEx => (StatusCodes.Status400BadRequest, "Domain Validation Error", domainEx.Message),
            KeyNotFoundException notFoundEx => (StatusCodes.Status404NotFound, "Resource Not Found", notFoundEx.Message),
            InvalidOperationException conflictEx => (StatusCodes.Status409Conflict, "Conflict", conflictEx.Message),
            DbUpdateException dbEx when dbEx.InnerException is PostgresException { SqlState: "23503" } =>
                (StatusCodes.Status409Conflict, "Referential Integrity Conflict", "Cannot delete or modify this record because dependent records exist."),
            DbUpdateException dbEx when dbEx.InnerException is PostgresException { SqlState: "23505" } =>
                (StatusCodes.Status409Conflict, "Unique Constraint Violation", "A record with the same unique key already exists."),
            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error", "An unexpected server error occurred.")
        };

        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        });
    }
}
