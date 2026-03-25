namespace CineSync.Application.Mappers;

using AutoMapper;
using CineSync.Domain.Entities;
using CineSync.Application.DTOs.User;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<User, UserResponseDto>()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.DateCreated, opt => opt.MapFrom(src => src.DateCreated));
    }
}
