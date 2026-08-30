using AutoMapper;
using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Domain.Entities;

namespace MenueOrder.Application.Mapping;

public class MenuProfile : Profile
{
    public MenuProfile()
    {
        CreateMap<MenuCategory, MenuCategoryDto>()
            .ForMember(dest => dest.ItemCount, opt => opt.MapFrom(src => src.Items.Count));

        CreateMap<Modifier, ModifierDto>();

        CreateMap<ModifierGroup, ModifierGroupDto>()
            .ForMember(dest => dest.SelectionType, opt => opt.MapFrom(src => src.SelectionType.ToString()));

        CreateMap<MenuItem, MenuItemDto>()
            .ForMember(dest => dest.Availability, opt => opt.MapFrom(src => src.Availability.ToString()))
            .ForMember(dest => dest.StationName, opt => opt.MapFrom(src => src.Station != null ? src.Station.Name : null))
            .ForMember(dest => dest.ModifierGroupIds, opt => opt.MapFrom(src => src.ModifierGroups.Select(g => g.Id)))
            .ForMember(dest => dest.ModifierGroupNames, opt => opt.MapFrom(src => src.ModifierGroups.Select(g => g.Name)));
    }
}
