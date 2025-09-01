using Microsoft.AspNetCore.Mvc;
using MediatR;
using Application.Commands;
using Application.Queries;
using Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using API.Models;

namespace API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(Roles = "SuperAdmin")]
public class RolesController : BaseController
{
    private readonly IMediator _mediator;

    public RolesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<RoleDto>>>> GetAllRoles()
    {
        var query = new GetAllRolesQuery();
        var roles = await _mediator.Send(query);
        return SuccessResponse<IEnumerable<RoleDto>>(roles, "Roles retrieved successfully");
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<RoleDto>>> GetRoleById(Guid id)
    {
        var query = new GetRoleByIdQuery(id);
        var role = await _mediator.Send(query);

        if (role == null)
        {
            return NotFoundResponse<RoleDto>($"Role with ID '{id}' was not found");
        }

        return SuccessResponse<RoleDto>(role, "Role retrieved successfully");
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<RoleDto>>> CreateRole([FromBody] CreateRoleRequest request)
    {
        try
        {
            var command = new CreateRoleCommand(request);
            var role = await _mediator.Send(command);
            return StatusCode(201, ApiResponse<RoleDto>.SuccessResult(role, "Role created successfully", 201));
        }
        catch (InvalidOperationException ex)
        {
            return ErrorResponse<RoleDto>(ex.Message, new[] { ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<RoleDto>>> UpdateRole(Guid id, [FromBody] UpdateRoleRequest request)
    {
        try
        {
            var command = new UpdateRoleCommand(id, request);
            var role = await _mediator.Send(command);
            return SuccessResponse<RoleDto>(role, "Role updated successfully");
        }
        catch (InvalidOperationException ex)
        {
            return ErrorResponse<RoleDto>(ex.Message, new[] { ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse>> DeleteRole(Guid id)
    {
        try
        {
            var command = new DeleteRoleCommand(id);
            var result = await _mediator.Send(command);

            if (!result)
            {
                return NotFoundResponse($"Role with ID '{id}' was not found");
            }

            return StatusCode(200, ApiResponse.SuccessResult("Role deleted successfully", 200));
        }
        catch (InvalidOperationException ex)
        {
            return ErrorResponse(ex.Message, new[] { ex.Message });
        }
    }
}
