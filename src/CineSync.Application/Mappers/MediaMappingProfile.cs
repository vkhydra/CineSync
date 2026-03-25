namespace CineSync.Application.Mappers;

using AutoMapper;
using CineSync.Domain.Entities;
using CineSync.Application.DTOs.Media;

public class MediaMappingProfile : Profile
{
    public MediaMappingProfile()
    {
        CreateMap<Media, MediaResponseDto>()
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.Year, opt => opt.MapFrom(src => src.Year))
            .ForMember(dest => dest.DateCreated, opt => opt.MapFrom(src => src.DateCreated));
    }
}
