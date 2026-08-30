using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using MenueOrder.Domain.Interfaces;

namespace MenueOrder.Application.Features.Tables.Commands.DeleteTable;

public class DeleteTableCommandHandler : IRequestHandler<DeleteTableCommand>
{
    private readonly IRepository<Table> _tableRepository;
    private readonly ICurrentUser _currentUser;

    public DeleteTableCommandHandler(IRepository<Table> tableRepository, ICurrentUser currentUser)
    {
        _tableRepository = tableRepository;
        _currentUser = currentUser;
    }

    public async Task Handle(DeleteTableCommand request, CancellationToken cancellationToken)
    {
        var table = await _tableRepository.GetByIdAsync(request.TableId, cancellationToken)
            ?? throw new NotFoundException(nameof(Table), request.TableId);

        if (!_currentUser.HasRole(Role.Owner) && !_currentUser.HasRoleForBranch(Role.Admin, table.BranchId))
        {
            throw new ForbiddenException("You can only manage tables for branches you manage.");
        }

        // TODO(Feature 05): block delete when the table has TableSession history once that entity exists —
        // today no session can exist yet, so "never used" is trivially true for every table.
        if (table.Status != TableStatus.Available && table.Status != TableStatus.Maintenance && table.Status != TableStatus.Closed)
        {
            throw new ConflictException("This table has an active session and cannot be deleted.");
        }

        _tableRepository.Remove(table);
        await _tableRepository.SaveChangesAsync(cancellationToken);
    }
}
