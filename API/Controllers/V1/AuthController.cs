using Microsoft.AspNetCore.Mvc;
using MediatR;
using Application.Commands;
using Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using API.Models;

namespace API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController : BaseController
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register([FromBody] RegisterRequest request)
    {
        var command = new RegisterCommand(request);
        var result = await _mediator.Send(command);

        if (!result.Success)
        {
            return ErrorResponse<AuthResponseDto>(result.Message, new[] { result.Message });
        }

        return SuccessResponse<AuthResponseDto>(result, "Registration successful", 201);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login([FromBody] LoginRequest request)
    {
        var command = new LoginCommand(request);
        var result = await _mediator.Send(command);

        if (!result.Success)
        {
            return UnauthorizedResponse<AuthResponseDto>(result.Message);
        }

        return SuccessResponse(result, "Login successful");
    }

    [HttpGet("me")]
    [Authorize]
    public ActionResult<ApiResponse<object>> GetCurrentUser()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
        {
            return UnauthorizedResponse<object>("Invalid token");
        }

        var userData = new
        {
            Id = userGuid,
            Email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value,
            Name = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value,
            Role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value,
            FirstName = User.FindFirst("FirstName")?.Value,
            LastName = User.FindFirst("LastName")?.Value
        };

        return SuccessResponse<object>(userData, "User information retrieved successfully");
    }
}
