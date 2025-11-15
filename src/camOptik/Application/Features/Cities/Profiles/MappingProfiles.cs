using Application.Features.Cities.Commands.Create;
using Application.Features.Cities.Commands.Delete;
using Application.Features.Cities.Commands.Update;
using Application.Features.Cities.Queries.GetById;
using Application.Features.Cities.Queries.GetList;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.Cities.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateCityCommand, City>().ReverseMap();
        CreateMap<City, CreatedCityResponse>().ReverseMap();

        CreateMap<UpdateCityCommand, City>().ReverseMap();
        CreateMap<City, UpdatedCityResponse>().ReverseMap();

        CreateMap<DeleteCityCommand, City>().ReverseMap();
        CreateMap<City, DeletedCityResponse>().ReverseMap();

        CreateMap<City, GetByIdCityResponse>().ReverseMap();

        CreateMap<City, GetListCityListItemDto>().ReverseMap();
        CreateMap<IPaginate<City>, GetListResponse<GetListCityListItemDto>>().ReverseMap();
    }
}