using MediatR;
using Application.Commands;
using Application.DTOs;
using Domain.Interfaces;
using Domain.Entities;
using AutoMapper;

namespace Application.Handlers;

public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, RoleDto>
{
    private readonly IRoleRepository _roleRepository;
    private readonly IMapper _mapper;

    public CreateRoleCommandHandler(IRoleRepository roleRepository, IMapper mapper)
    {
        _roleRepository = roleRepository;
        _mapper = mapper;
    }

    public async Task<RoleDto> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        // Check if role name already exists
        var existingRole = await _roleRepository.GetByNameAsync(request.Request.Name);
        if (existingRole != null)
        {
            throw new InvalidOperationException($"Role with name '{request.Request.Name}' already exists");
        }

        // Create role using AutoMapper
        var role = _mapper.Map<Role>(request.Request);
        role.Id = Guid.NewGuid();

        await _roleRepository.AddAsync(role);

        return _mapper.Map<RoleDto>(role);
    }
}

public class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, RoleDto>
{
    private readonly IRoleRepository _roleRepository;
    private readonly IMapper _mapper;

    public UpdateRoleCommandHandler(IRoleRepository roleRepository, IMapper mapper)
    {
        _roleRepository = roleRepository;
        _mapper = mapper;
    }

    public async Task<RoleDto> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _roleRepository.GetByIdAsync(request.Id);
        if (role == null)
        {
            throw new InvalidOperationException($"Role with ID '{request.Id}' not found");
        }

        // Check if new name conflicts with existing role (excluding current role)
        var existingRole = await _roleRepository.GetByNameAsync(request.Request.Name);
        if (existingRole != null && existingRole.Id != request.Id)
        {
            throw new InvalidOperationException($"Role with name '{request.Request.Name}' already exists");
        }

        // Update role using AutoMapper
        _mapper.Map(request.Request, role);

        await _roleRepository.UpdateAsync(role);

        return _mapper.Map<RoleDto>(role);
    }
}

public class DeleteRoleCommandHandler : IRequestHandler<DeleteRoleCommand, bool>
{
    private readonly IRoleRepository _roleRepository;

    public DeleteRoleCommandHandler(IRoleRepository roleRepository)
    {
        _roleRepository = roleRepository;
    }

    public async Task<bool> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _roleRepository.GetByIdAsync(request.Id);
        if (role == null)
        {
            return false;
        }

        // Check if role has users assigned
        if (role.Users.Any())
        {
            throw new InvalidOperationException($"Cannot delete role '{role.Name}' because it has users assigned to it");
        }

        await _roleRepository.DeleteAsync(request.Id);
        return true;
    }
}
