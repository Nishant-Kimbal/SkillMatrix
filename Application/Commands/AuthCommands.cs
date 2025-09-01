using MediatR;
using Application.DTOs;

namespace Application.Commands;

public record RegisterCommand(RegisterRequest Request) : IRequest<AuthResponseDto>;

public record LoginCommand(LoginRequest Request) : IRequest<AuthResponseDto>;
