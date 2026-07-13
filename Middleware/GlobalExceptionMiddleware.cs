using ProductApi_Advanced.Models;
using ProductApi_Advanced.Exceptions;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;


namespace ProductApi_Advanced.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Chuyển request đến middleware hoặc controller tiếp theo
            await _next(context);
        }
        catch (Exception ex)
        {
            // Nếu có lỗi thì xử lý tại đây
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        int statusCode;
        string message;

        if (exception is NotFoundException)
        {
            statusCode = StatusCodes.Status404NotFound;
            message = exception.Message;
        }
        else if (exception is BadRequestException)
        {
            statusCode = StatusCodes.Status400BadRequest;
            message = exception.Message;
        }
        else if (exception is ConflictException)
        {
            statusCode = StatusCodes.Status409Conflict;
            message = exception.Message;
        }
        else if (exception is DbUpdateException dbUpdateException &&
         dbUpdateException.InnerException is PostgresException postgresException &&
         postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            statusCode = StatusCodes.Status409Conflict;
            message = "Dữ liệu đã tồn tại.";
        }

        else
        {
            statusCode = StatusCodes.Status500InternalServerError;
            message = "Đã xảy ra lỗi hệ thống.";
        }

        context.Response.StatusCode = statusCode;

        var response = new ApiResponse<object>
        {
            Success = false,
            Message = message,
            Data = null
        };

        var json = JsonSerializer.Serialize(response);

        await context.Response.WriteAsync(json);
    }
}