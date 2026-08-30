using AutoMapper;
using MenueOrder.Application.Features.Restaurants.DTOs;
using MenueOrder.Domain.Entities;

namespace MenueOrder.Application.Mapping;

public class RestaurantProfile : Profile
{
    public RestaurantProfile()
    {
        CreateMap<Restaurant, RestaurantDto>()
            .ForMember(dest => dest.BranchCount, opt => opt.Ignore());
    }
}
