using Application.Features.Streets.Commands.Create;
using Application.Features.Streets.Commands.Delete;
using Application.Features.Streets.Commands.Update;
using Application.Features.Streets.Queries.GetById;
using Application.Features.Streets.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.Streets.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateStreetCommand, Street>().ReverseMap();
        CreateMap<Street, CreatedStreetResponse>().ReverseMap();

        CreateMap<UpdateStreetCommand, Street>().ReverseMap();
        CreateMap<Street, UpdatedStreetResponse>().ReverseMap();

        CreateMap<DeleteStreetCommand, Street>().ReverseMap();
        CreateMap<Street, DeletedStreetResponse>().ReverseMap();

        CreateMap<Street, GetByIdStreetResponse>()
            .ForMember(destinationMember: s => s.NeighbourhoodName, memberOptions: opt => opt.MapFrom(s => s.Neighbourhood.Name))
            .ReverseMap();

        CreateMap<Street, GetListStreetListItemDto>()
            .ForMember(destinationMember: s => s.NeighbourhoodName, memberOptions: opt => opt.MapFrom(s => s.Neighbourhood.Name))
            .ReverseMap();

        CreateMap<IPaginate<Street>, GetListResponse<GetListStreetListItemDto>>().ReverseMap();
    }
}