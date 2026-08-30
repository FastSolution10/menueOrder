using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Staff.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResultDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _tokenService;
    private readonly IMapper _mapper;

    public LoginCommandHandler(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        IJwtTokenService tokenService,
        IMapper mapper)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _mapper = mapper;
    }

    public async Task<AuthResultDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var identifier = request.EmailOrPhone.Trim().ToLowerInvariant();

        var matches = await _context.StaffUsers
            .Include(u => u.Assignments).ThenInclude(a => a.Stations)
            .Where(u => u.Email == identifier || u.Phone == request.EmailOrPhone.Trim())
            .ToListAsync(cancellationToken);

        // Email/phone are only unique per restaurant, so a shared value across restaurants is ambiguous here.
        var staffUser = matches.Count == 1 ? matches[0] : null;

        if (staffUser is null || !_passwordHasher.Verify(request.Password, staffUser.PasswordHash))
        {
            throw new AuthenticationFailedException("Invalid email/phone or password.");
        }

        if (staffUser.Status == StaffUserStatus.Suspended)
        {
            throw new AuthenticationFailedException("This account has been suspended.");
        }

        staffUser.LastLoginAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        var token = _tokenService.GenerateToken(staffUser, staffUser.Assignments);

        return new AuthResultDto
        {
            AccessToken = token.AccessToken,
            ExpiresAtUtc = token.ExpiresAtUtc,
            User = _mapper.Map<StaffUserDto>(staffUser),
        };
    }
}
