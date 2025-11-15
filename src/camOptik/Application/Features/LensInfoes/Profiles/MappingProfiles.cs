using Application.Features.LensInfoes.Commands.Create;
using Application.Features.LensInfoes.Commands.Delete;
using Application.Features.LensInfoes.Commands.Update;
using Application.Features.LensInfoes.Queries.GetById;
using Application.Features.LensInfoes.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.LensInfoes.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateLensInfoCommand, LensInfo>().ReverseMap();
        CreateMap<LensInfo, CreatedLensInfoResponse>().ReverseMap();

        CreateMap<UpdateLensInfoCommand, LensInfo>().ReverseMap();
        CreateMap<LensInfo, UpdatedLensInfoResponse>().ReverseMap();

        CreateMap<DeleteLensInfoCommand, LensInfo>().ReverseMap();
        CreateMap<LensInfo, DeletedLensInfoResponse>().ReverseMap();

        CreateMap<LensInfo, GetByIdLensInfoResponse>()
            .ForMember(destinationMember: li => li.LensMaterialName, memberOptions: opt => opt.MapFrom(li => li.LensMaterial.Material.Name))
            .ForMember(destinationMember: li => li.LensColorName, memberOptions: opt => opt.MapFrom(li => li.LensColor.Color.Name))
            .ReverseMap();

        CreateMap<LensInfo, GetListLensInfoListItemDto>()
            .ForMember(destinationMember: li => li.LensMaterialName, memberOptions: opt => opt.MapFrom(li => li.LensMaterial.Material.Name))
            .ForMember(destinationMember: li => li.LensColorName, memberOptions: opt => opt.MapFrom(li => li.LensColor.Color.Name))
            .ReverseMap();

        CreateMap<IPaginate<LensInfo>, GetListResponse<GetListLensInfoListItemDto>>().ReverseMap();
    }
}