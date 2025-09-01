using MediatR;
using Application.DTOs;

namespace Application.Queries;

public record GetRoleByIdQuery(Guid Id) : IRequest<RoleDto?>;

public record GetAllRolesQuery : IRequest<IEnumerable<RoleDto>>;


