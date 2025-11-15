using Application.Features.Counties.Commands.Create;
using Application.Features.Counties.Commands.Delete;
using Application.Features.Counties.Commands.Update;
using Application.Features.Counties.Queries.GetById;
using Application.Features.Counties.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.Counties.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateCountyCommand, County>().ReverseMap();
        CreateMap<County, CreatedCountyResponse>().ReverseMap();

        CreateMap<UpdateCountyCommand, County>().ReverseMap();
        CreateMap<County, UpdatedCountyResponse>().ReverseMap();

        CreateMap<DeleteCountyCommand, County>().ReverseMap();
        CreateMap<County, DeletedCountyResponse>().ReverseMap();

        CreateMap<County, GetByIdCountyResponse>()
            .ForMember(destinationMember: c => c.CityName, memberOptions: opt => opt.MapFrom(c => c.City.Name))
            .ReverseMap();

        CreateMap<County, GetListCountyListItemDto>()
            .ForMember(destinationMember: c => c.CityName, memberOptions: opt => opt.MapFrom(c => c.City.Name))
            .ReverseMap();

        CreateMap<IPaginate<County>, GetListResponse<GetListCountyListItemDto>>().ReverseMap();
    }
}