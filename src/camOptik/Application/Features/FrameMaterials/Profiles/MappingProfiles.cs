using Application.Features.FrameMaterials.Commands.Create;
using Application.Features.FrameMaterials.Commands.Delete;
using Application.Features.FrameMaterials.Commands.Update;
using Application.Features.FrameMaterials.Queries.GetById;
using Application.Features.FrameMaterials.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.FrameMaterials.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateFrameMaterialCommand, FrameMaterial>().ReverseMap();
        CreateMap<FrameMaterial, CreatedFrameMaterialResponse>().ReverseMap();

        CreateMap<UpdateFrameMaterialCommand, FrameMaterial>().ReverseMap();
        CreateMap<FrameMaterial, UpdatedFrameMaterialResponse>().ReverseMap();

        CreateMap<DeleteFrameMaterialCommand, FrameMaterial>().ReverseMap();
        CreateMap<FrameMaterial, DeletedFrameMaterialResponse>().ReverseMap();

        CreateMap<FrameMaterial, GetByIdFrameMaterialResponse>()
            .ForMember(destinationMember: fm => fm.MaterialName, memberOptions: opt => opt.MapFrom(fm => fm.Material.Name))
            .ReverseMap();

        CreateMap<FrameMaterial, GetListFrameMaterialListItemDto>()
            .ForMember(destinationMember: fm => fm.MaterialName, memberOptions: opt => opt.MapFrom(fm => fm.Material.Name))
            .ReverseMap();

        CreateMap<IPaginate<FrameMaterial>, GetListResponse<GetListFrameMaterialListItemDto>>().ReverseMap();
    }
}