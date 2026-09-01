using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Branches.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Exceptions;
using MenueOrder.Domain.Interfaces;

namespace MenueOrder.Application.Features.Branches.Commands.UpdateBranchStatus;

public class UpdateBranchStatusCommandHandler : IRequestHandler<UpdateBranchStatusCommand, BranchDto>
{
    private readonly IRepository<Branch> _repository;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public UpdateBranchStatusCommandHandler(IRepository<Branch> repository, ICurrentUser currentUser, IMapper mapper)
    {
        _repository = repository;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<BranchDto> Handle(UpdateBranchStatusCommand request, CancellationToken cancellationToken)
    {
        var branch = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Branch), request.Id);

        if (_currentUser.IsAuthenticated && _currentUser.RestaurantId != branch.RestaurantId)
        {
            throw new ForbiddenException("You cannot access a different restaurant.");
        }

        branch.Status = request.Status;
        branch.UpdatedAt = DateTime.UtcNow;

        _repository.Update(branch);
        await _repository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<BranchDto>(branch);
    }
}
