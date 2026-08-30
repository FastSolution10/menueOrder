using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using MenueOrder.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Staff.Commands.CreateOwner;

public class CreateOwnerCommandHandler : IRequestHandler<CreateOwnerCommand, StaffUserDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IRepository<StaffUser> _staffUserRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IMapper _mapper;

    public CreateOwnerCommandHandler(
        IApplicationDbContext context,
        IRepository<StaffUser> staffUserRepository,
        IPasswordHasher passwordHasher,
        IMapper mapper)
    {
        _context = context;
        _staffUserRepository = staffUserRepository;
        _passwordHasher = passwordHasher;
        _mapper = mapper;
    }

    public async Task<StaffUserDto> Handle(CreateOwnerCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await _context.Restaurants.FirstOrDefaultAsync(r => r.Id == request.RestaurantId, cancellationToken)
            ?? throw new NotFoundException(nameof(Restaurant), request.RestaurantId);

        var ownerExists = await _context.StaffAssignments
            .AnyAsync(a => a.Role == Role.Owner && a.StaffUser.RestaurantId == restaurant.Id, cancellationToken);
        if (ownerExists)
        {
            throw new ConflictException("This restaurant already has an Owner account.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        var emailTaken = await _context.StaffUsers.AnyAsync(u => u.RestaurantId == restaurant.Id && u.Email == email, cancellationToken);
        if (emailTaken)
        {
            throw new ConflictException("A staff user with this email already exists.");
        }

        var staffUser = new StaffUser
        {
            RestaurantId = restaurant.Id,
            Name = request.Name,
            Email = email,
            PasswordHash = _passwordHasher.Hash(request.Password),
            Status = StaffUserStatus.Active,
            Assignments = { new StaffAssignment { Role = Role.Owner, BranchId = null } },
        };

        await _staffUserRepository.AddAsync(staffUser, cancellationToken);
        await _staffUserRepository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<StaffUserDto>(staffUser);
    }
}
