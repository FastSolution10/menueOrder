using System.Text.Json;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Payments.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Payments.Queries.GetReceiptDetail;

public class GetReceiptDetailQueryHandler : IRequestHandler<GetReceiptDetailQuery, ReceiptDetailDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;

    public GetReceiptDetailQueryHandler(IApplicationDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<ReceiptDetailDto> Handle(GetReceiptDetailQuery request, CancellationToken cancellationToken)
    {
        var receipt = await _context.Receipts.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == request.ReceiptId, cancellationToken)
            ?? throw new NotFoundException(nameof(Receipt), request.ReceiptId);

        if (!_currentUser.HasRole(Role.Owner)
            && !_currentUser.HasRoleForBranch(Role.Admin, receipt.BranchId)
            && !_currentUser.HasRoleForBranch(Role.Captain, receipt.BranchId))
        {
            throw new ForbiddenException("You can only view table history for branches you manage.");
        }

        var snapshot = JsonSerializer.Deserialize<ReceiptSnapshot>(receipt.SnapshotJson)
            ?? throw new ConflictException("This receipt's snapshot could not be read.");

        return new ReceiptDetailDto
        {
            Id = receipt.Id,
            TableNumber = receipt.TableNumber,
            GrandTotal = receipt.GrandTotal,
            ClosedAt = receipt.ClosedAt,
            Account = snapshot.Account,
            Payments = snapshot.Payments,
        };
    }
}
