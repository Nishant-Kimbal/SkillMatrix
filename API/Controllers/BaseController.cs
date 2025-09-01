using Microsoft.AspNetCore.Mvc;
using API.Models;

namespace API.Controllers;

[ApiController]
public abstract class BaseController : ControllerBase
{
    protected ActionResult<ApiResponse<T>> SuccessResponse<T>(T data, string message = "Success", int statusCode = 200)
    {
        var response = ApiResponse<T>.SuccessResult(data, message, statusCode);
        return StatusCode(statusCode, response);
    }

    protected ActionResult<ApiResponse> SuccessResponse(string message = "Success", int statusCode = 200)
    {
        var response = ApiResponse.SuccessResult(message, statusCode);
        return StatusCode(statusCode, response);
    }

    protected ActionResult<ApiResponse<T>> ErrorResponse<T>(string message, string[]? errors = null, int statusCode = 400)
    {
        var response = ApiResponse<T>.ErrorResult(message, errors, statusCode);
        return StatusCode(statusCode, response);
    }

    protected ActionResult<ApiResponse> ErrorResponse(string message, string[]? errors = null, int statusCode = 400)
    {
        var response = ApiResponse.ErrorResult(message, errors, statusCode);
        return StatusCode(statusCode, response);
    }

    protected ActionResult<ApiResponse<T>> NotFoundResponse<T>(string message = "Resource not found")
    {
        var response = ApiResponse<T>.NotFoundResult(message);
        return StatusCode(404, response);
    }

    protected ActionResult<ApiResponse> NotFoundResponse(string message = "Resource not found")
    {
        var response = ApiResponse.NotFoundResult(message);
        return StatusCode(404, response);
    }

    protected ActionResult<ApiResponse<T>> UnauthorizedResponse<T>(string message = "Unauthorized")
    {
        var response = ApiResponse<T>.UnauthorizedResult(message);
        return StatusCode(401, response);
    }

    protected ActionResult<ApiResponse> UnauthorizedResponse(string message = "Unauthorized")
    {
        var response = ApiResponse.UnauthorizedResult(message);
        return StatusCode(401, response);
    }

    protected ActionResult<ApiResponse<T>> ForbiddenResponse<T>(string message = "Forbidden")
    {
        var response = ApiResponse<T>.ForbiddenResult(message);
        return StatusCode(403, response);
    }

    protected ActionResult<ApiResponse> ForbiddenResponse(string message = "Forbidden")
    {
        var response = ApiResponse.ForbiddenResult(message);
        return StatusCode(403, response);
    }

    protected ActionResult<ApiResponse<T>> ValidationErrorResponse<T>(string message, string[] errors)
    {
        var response = ApiResponse<T>.ValidationErrorResult(message, errors);
        return StatusCode(422, response);
    }

    protected ActionResult<ApiResponse> ValidationErrorResponse(string message, string[] errors)
    {
        var response = ApiResponse.ValidationErrorResult(message, errors);
        return StatusCode(422, response);
    }
}
