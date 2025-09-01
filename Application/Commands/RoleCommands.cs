using MediatR;
using Application.DTOs;

namespace Application.Commands;

public record CreateRoleCommand(CreateRoleRequest Request) : IRequest<RoleDto>;

public record UpdateRoleCommand(Guid Id, UpdateRoleRequest Request) : IRequest<RoleDto>;

public record DeleteRoleCommand(Guid Id) : IRequest<bool>;


