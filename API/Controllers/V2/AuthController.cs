using Microsoft.AspNetCore.Mvc;
using MediatR;
using Application.Commands;
using Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using API.Models;

namespace API.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController : BaseController
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    //[HttpPost("register")]
    //[AllowAnonymous]
    //public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register([FromBody] RegisterRequest request)
    //{
    //    var command = new RegisterCommand(request);
    //    var result = await _mediator.Send(command);

    //    if (!result.Success)
    //    {
    //        return ErrorResponse<AuthResponseDto>(result.Message, new[] { result.Message });
    //    }

    //    return SuccessResponse<AuthResponseDto>(result, "Registration successful", 201);
    //}

    //[HttpPost("login")]
    //[AllowAnonymous]
    //public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login([FromBody] LoginRequest request)
    //{
    //    var command = new LoginCommand(request);
    //    var result = await _mediator.Send(command);

    //    if (!result.Success)
    //    {
    //        return UnauthorizedResponse<AuthResponseDto>(result.Message);
    //    }

    //    return SuccessResponse(result, "Login successful");
    //}

    //[HttpGet("me")]
    //[Authorize]
    //public ActionResult<ApiResponse<object>> GetCurrentUser()
    //{
    //    var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    //    if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
    //    {
    //        return UnauthorizedResponse<object>("Invalid or expired token");
    //    }

    //    var userData = new
    //    {
    //        Id = userGuid,
    //        Email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value,
    //        Name = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value,
    //        Role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value,
    //        FirstName = User.FindFirst("FirstName")?.Value,
    //        LastName = User.FindFirst("LastName")?.Value,
    //        Claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList()
    //    };

    //    return SuccessResponse<object>(userData, "User information retrieved successfully");
    //}

    //[HttpPost("refresh")]
    //[Authorize]
    //public ActionResult<ApiResponse<object>> RefreshToken()
    //{
    //    // This is a placeholder for token refresh functionality
    //    var refreshData = new { refreshToken = "new-refresh-token-here" };
    //    return SuccessResponse<object>(refreshData, "Token refresh endpoint - implement your refresh logic here");
    //}

    //[HttpPost("logout")]
    //[Authorize]
    //public ActionResult<ApiResponse<object>> Logout()
    //{
    //    // This is a placeholder for logout functionality
    //    var logoutData = new { logoutTime = DateTime.UtcNow };
    //    return SuccessResponse<object>(logoutData, "Logout successful");
    //}

    //// V2: New endpoint for password change
    //[HttpPost("change-password")]
    //[Authorize]
    //public ActionResult<ApiResponse<object>> ChangePassword([FromBody] object request)
    //{
    //    // This is a placeholder for password change functionality
    //    var changeData = new { changedAt = DateTime.UtcNow };
    //    return SuccessResponse<object>(changeData, "Password change endpoint - implement your password change logic here");
    //}

    //// V2: New endpoint for account verification
    //[HttpPost("verify-email")]
    //[AllowAnonymous]
    //public ActionResult<ApiResponse<object>> VerifyEmail([FromBody] object request)
    //{
    //    // This is a placeholder for email verification functionality
    //    var verifyData = new { verifiedAt = DateTime.UtcNow };
    //    return SuccessResponse<object>(verifyData, "Email verification endpoint - implement your verification logic here");
    //}
}
