using MediatR;
using MenueOrder.Application.Features.Sessions.DTOs;

namespace MenueOrder.Application.Features.Sessions.Commands.ScanTable;

public record ScanTableCommand(
    string QrToken,
    decimal? Latitude,
    decimal? Longitude,
    string? ExistingCustomerSessionToken) : IRequest<ScanResultDto>;
