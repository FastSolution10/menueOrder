using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Tables.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using MenueOrder.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Tables.Commands.CreateTable;

public class CreateTableCommandHandler : IRequestHandler<CreateTableCommand, TableDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IRepository<Table> _tableRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public CreateTableCommandHandler(
        IApplicationDbContext context,
        IRepository<Table> tableRepository,
        ICurrentUser currentUser,
        IMapper mapper)
    {
        _context = context;
        _tableRepository = tableRepository;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<TableDto> Handle(CreateTableCommand request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branches.FirstOrDefaultAsync(b => b.Id == request.BranchId, cancellationToken)
            ?? throw new NotFoundException(nameof(Branch), request.BranchId);

        if (!_currentUser.HasRole(Role.Owner) && !_currentUser.HasRoleForBranch(Role.Admin, branch.Id))
        {
            throw new ForbiddenException("You can only manage tables for branches you manage.");
        }

        int number;
        if (request.TableNumber.HasValue)
        {
            number = request.TableNumber.Value;
            var exists = await _context.Tables.AnyAsync(t => t.BranchId == branch.Id && t.TableNumber == number, cancellationToken);
            if (exists)
            {
                throw new ConflictException($"Table number {number} already exists for this branch.");
            }
        }
        else
        {
            var maxNumber = await _context.Tables
                .Where(t => t.BranchId == branch.Id)
                .Select(t => (int?)t.TableNumber)
                .MaxAsync(cancellationToken);
            number = (maxNumber ?? 0) + 1;
        }

        var table = new Table
        {
            BranchId = branch.Id,
            TableNumber = number,
            QrToken = OpaqueTokenGenerator.Generate(),
            QrGeneratedAt = DateTime.UtcNow,
        };

        await _tableRepository.AddAsync(table, cancellationToken);
        await _tableRepository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<TableDto>(table);
    }
}
