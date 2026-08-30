using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Tables.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using MenueOrder.Domain.Interfaces;

namespace MenueOrder.Application.Features.Tables.Commands.SetTableStatus;

public class SetTableStatusCommandHandler : IRequestHandler<SetTableStatusCommand, TableDto>
{
    private readonly IRepository<Table> _tableRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public SetTableStatusCommandHandler(IRepository<Table> tableRepository, ICurrentUser currentUser, IMapper mapper)
    {
        _tableRepository = tableRepository;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<TableDto> Handle(SetTableStatusCommand request, CancellationToken cancellationToken)
    {
        var table = await _tableRepository.GetByIdAsync(request.TableId, cancellationToken)
            ?? throw new NotFoundException(nameof(Table), request.TableId);

        if (!_currentUser.HasRole(Role.Owner) && !_currentUser.HasRoleForBranch(Role.Admin, table.BranchId))
        {
            throw new ForbiddenException("You can only manage tables for branches you manage.");
        }

        table.Status = request.Status;

        _tableRepository.Update(table);
        await _tableRepository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<TableDto>(table);
    }
}
