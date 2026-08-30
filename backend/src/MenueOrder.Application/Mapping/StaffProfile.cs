using AutoMapper;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Domain.Entities;

namespace MenueOrder.Application.Mapping;

public class StaffProfile : Profile
{
    public StaffProfile()
    {
        CreateMap<Station, StationDto>()
            .ForMember(dest => dest.OutputMode, opt => opt.MapFrom(src => src.OutputMode.ToString()));

        CreateMap<StaffAssignment, StaffAssignmentDto>()
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()))
            .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch != null ? src.Branch.Name : null))
            .ForMember(dest => dest.StationIds, opt => opt.MapFrom(src => src.Stations.Select(s => s.Id)))
            .ForMember(dest => dest.StationNames, opt => opt.MapFrom(src => src.Stations.Select(s => s.Name)));

        CreateMap<StaffUser, StaffUserDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.TemporaryPassword, opt => opt.Ignore());
    }
}
