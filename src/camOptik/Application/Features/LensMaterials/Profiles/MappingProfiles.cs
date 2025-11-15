using Application.Features.LensMaterials.Commands.Create;
using Application.Features.LensMaterials.Commands.Delete;
using Application.Features.LensMaterials.Commands.Update;
using Application.Features.LensMaterials.Queries.GetById;
using Application.Features.LensMaterials.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.LensMaterials.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateLensMaterialCommand, LensMaterial>().ReverseMap();
        CreateMap<LensMaterial, CreatedLensMaterialResponse>().ReverseMap();

        CreateMap<UpdateLensMaterialCommand, LensMaterial>().ReverseMap();
        CreateMap<LensMaterial, UpdatedLensMaterialResponse>().ReverseMap();

        CreateMap<DeleteLensMaterialCommand, LensMaterial>().ReverseMap();
        CreateMap<LensMaterial, DeletedLensMaterialResponse>().ReverseMap();

        CreateMap<LensMaterial, GetByIdLensMaterialResponse>()
            .ForMember(destinationMember: lm => lm.MaterialName, memberOptions: opt => opt.MapFrom(lm => lm.Material.Name))
            .ReverseMap();

        CreateMap<LensMaterial, GetListLensMaterialListItemDto>()
            .ForMember(destinationMember: lm => lm.MaterialName, memberOptions: opt => opt.MapFrom(lm => lm.Material.Name))
            .ReverseMap();

        CreateMap<IPaginate<LensMaterial>, GetListResponse<GetListLensMaterialListItemDto>>().ReverseMap();
    }
}