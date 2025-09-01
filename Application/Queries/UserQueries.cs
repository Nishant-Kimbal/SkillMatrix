using MediatR;
using Application.DTOs;

namespace Application.Queries;

public record GetUserByIdQuery(Guid Id) : IRequest<UserDto?>;

public record GetAllUsersQuery : IRequest<IEnumerable<UserDto>>;

public record LoginQuery(string Email, string Password) : IRequest<AuthResponseDto?>;
