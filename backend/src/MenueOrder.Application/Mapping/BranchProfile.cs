using AutoMapper;
using MenueOrder.Application.Features.Branches.DTOs;
using MenueOrder.Domain.Entities;

namespace MenueOrder.Application.Mapping;

public class BranchProfile : Profile
{
    public BranchProfile()
    {
        CreateMap<OpeningHour, OpeningHourDto>();

        CreateMap<Branch, BranchDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.TableCount, opt => opt.MapFrom(_ => 0))
            .ForMember(dest => dest.MenuItemCount, opt => opt.MapFrom(_ => 0));
    }
}
