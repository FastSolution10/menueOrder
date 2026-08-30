using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Tables.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Tables.Commands.GenerateTables;

public class GenerateTablesCommandHandler : IRequestHandler<GenerateTablesCommand, List<TableDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public GenerateTablesCommandHandler(IApplicationDbContext context, ICurrentUser currentUser, IMapper mapper)
    {
        _context = context;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<List<TableDto>> Handle(GenerateTablesCommand request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branches.FirstOrDefaultAsync(b => b.Id == request.BranchId, cancellationToken)
            ?? throw new NotFoundException(nameof(Branch), request.BranchId);

        if (!_currentUser.HasRole(Role.Owner) && !_currentUser.HasRoleForBranch(Role.Admin, branch.Id))
        {
            throw new ForbiddenException("You can only manage tables for branches you manage.");
        }

        var existingNumbers = await _context.Tables
            .Where(t => t.BranchId == branch.Id)
            .Select(t => t.TableNumber)
            .ToListAsync(cancellationToken);

        var starting = request.StartingNumber ?? (existingNumbers.Count == 0 ? 1 : existingNumbers.Max() + 1);
        var numbersToCreate = Enumerable.Range(starting, request.Count).ToList();

        var collisions = numbersToCreate.Intersect(existingNumbers).ToList();
        if (collisions.Count > 0)
        {
            throw new ConflictException($"Table number(s) {string.Join(", ", collisions)} already exist for this branch.");
        }

        var tables = numbersToCreate.Select(number => new Table
        {
            BranchId = branch.Id,
            TableNumber = number,
            QrToken = OpaqueTokenGenerator.Generate(),
            QrGeneratedAt = DateTime.UtcNow,
        }).ToList();

        _context.Tables.AddRange(tables);
        await _context.SaveChangesAsync(cancellationToken);

        return tables.OrderBy(t => t.TableNumber).Select(t => _mapper.Map<TableDto>(t)).ToList();
    }
}
