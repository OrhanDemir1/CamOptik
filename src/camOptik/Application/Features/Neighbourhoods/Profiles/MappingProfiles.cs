using Application.Features.Neighbourhoods.Commands.Create;
using Application.Features.Neighbourhoods.Commands.Delete;
using Application.Features.Neighbourhoods.Commands.Update;
using Application.Features.Neighbourhoods.Queries.GetById;
using Application.Features.Neighbourhoods.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.Neighbourhoods.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateNeighbourhoodCommand, Neighbourhood>().ReverseMap();
        CreateMap<Neighbourhood, CreatedNeighbourhoodResponse>().ReverseMap();

        CreateMap<UpdateNeighbourhoodCommand, Neighbourhood>().ReverseMap();
        CreateMap<Neighbourhood, UpdatedNeighbourhoodResponse>().ReverseMap();

        CreateMap<DeleteNeighbourhoodCommand, Neighbourhood>().ReverseMap();
        CreateMap<Neighbourhood, DeletedNeighbourhoodResponse>().ReverseMap();

        CreateMap<Neighbourhood, GetByIdNeighbourhoodResponse>()
            .ForMember(destinationMember: n => n.CountyName, memberOptions: opt => opt.MapFrom(n => n.County.Name))
            .ReverseMap();

        CreateMap<Neighbourhood, GetListNeighbourhoodListItemDto>()
            .ForMember(destinationMember: n => n.CountyName, memberOptions: opt => opt.MapFrom(n => n.County.Name))
            .ReverseMap();

        CreateMap<IPaginate<Neighbourhood>, GetListResponse<GetListNeighbourhoodListItemDto>>().ReverseMap();
    }
}