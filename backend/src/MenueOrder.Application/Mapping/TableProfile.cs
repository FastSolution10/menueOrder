using AutoMapper;
using MenueOrder.Application.Features.Tables.DTOs;
using MenueOrder.Domain.Entities;

namespace MenueOrder.Application.Mapping;

public class TableProfile : Profile
{
    public TableProfile()
    {
        CreateMap<Table, TableDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
    }
}
