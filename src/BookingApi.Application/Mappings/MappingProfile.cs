using AutoMapper;
using BookingApi.Application.DTO.Bookings;
using BookingApi.Application.DTO.Categories;
using BookingApi.Application.DTO.Resources;
using BookingApi.Domain.Entity;

namespace BookingApi.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ResourceCategory, CategoryDto>();

        CreateMap<Resource, ResourceDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name));

        CreateMap<Booking, BookingDto>()
            .ForMember(d => d.ResourceName, o => o.MapFrom(s => s.Resource.Name))
            .ForMember(d => d.UserEmail, o => o.MapFrom(s => s.User.Email))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));
    }
}
