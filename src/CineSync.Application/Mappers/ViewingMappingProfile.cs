namespace CineSync.Application.Mappers;

using AutoMapper;
using CineSync.Domain.Entities;
using CineSync.Application.DTOs.Viewing;

public class ViewingMappingProfile : Profile
{
    public ViewingMappingProfile()
    {
        CreateMap<MediaViewingRecord, ViewingRecordResponseDto>()
            .ForMember(dest => dest.StatusDescription, opt => opt.MapFrom(src => src.GetStatusDescription()));
    }
}
