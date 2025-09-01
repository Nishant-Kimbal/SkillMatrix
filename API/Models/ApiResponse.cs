namespace API.Models;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public int StatusCode { get; set; }
    public bool IsError => !Success;
    public string[]? Errors { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? RequestId { get; set; }

    public static ApiResponse<T> SuccessResult(T data, string message = "Success", int statusCode = 200)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data,
            StatusCode = statusCode
        };
    }

    public static ApiResponse<T> ErrorResult(string message, string[]? errors = null, int statusCode = 400)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Errors = errors ?? new[] { message },
            StatusCode = statusCode
        };
    }

    public static ApiResponse<T> NotFoundResult(string message = "Resource not found")
    {
        return ErrorResult(message, statusCode: 404);
    }

    public static ApiResponse<T> UnauthorizedResult(string message = "Unauthorized")
    {
        return ErrorResult(message, statusCode: 401);
    }

    public static ApiResponse<T> ForbiddenResult(string message = "Forbidden")
    {
        return ErrorResult(message, statusCode: 403);
    }

    public static ApiResponse<T> ValidationErrorResult(string message, string[] errors)
    {
        return ErrorResult(message, errors, 422);
    }
}

// Non-generic version for responses without data
public class ApiResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public bool IsError => !Success;
    public string[]? Errors { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? RequestId { get; set; }

    public static ApiResponse SuccessResult(string message = "Success", int statusCode = 200)
    {
        return new ApiResponse
        {
            Success = true,
            Message = message,
            StatusCode = statusCode
        };
    }

    public static ApiResponse ErrorResult(string message, string[]? errors = null, int statusCode = 400)
    {
        return new ApiResponse
        {
            Success = false,
            Message = message,
            Errors = errors ?? new[] { message },
            StatusCode = statusCode
        };
    }

    public static ApiResponse NotFoundResult(string message = "Resource not found")
    {
        return ErrorResult(message, statusCode: 404);
    }

    public static ApiResponse UnauthorizedResult(string message = "Unauthorized")
    {
        return ErrorResult(message, statusCode: 401);
    }

    public static ApiResponse ForbiddenResult(string message = "Forbidden")
    {
        return ErrorResult(message, statusCode: 403);
    }

    public static ApiResponse ValidationErrorResult(string message, string[] errors)
    {
        return ErrorResult(message, errors, 422);
    }
}


