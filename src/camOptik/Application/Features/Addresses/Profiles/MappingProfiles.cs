using Application.Features.Addresses.Commands.Create;
using Application.Features.Addresses.Commands.Delete;
using Application.Features.Addresses.Commands.Update;
using Application.Features.Addresses.Queries.GetById;
using Application.Features.Addresses.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.Addresses.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateAddressCommand, Address>().ReverseMap();
        CreateMap<Address, CreatedAddressResponse>().ReverseMap();

        CreateMap<UpdateAddressCommand, Address>().ReverseMap();
        CreateMap<Address, UpdatedAddressResponse>().ReverseMap();

        CreateMap<DeleteAddressCommand, Address>().ReverseMap();
        CreateMap<Address, DeletedAddressResponse>().ReverseMap();

        CreateMap<Address, GetByIdAddressResponse>()
            .ForMember(destinationMember: a => a.StreetName, memberOptions: opt => opt.MapFrom(a => a.Street.Name))
            .ForMember(destinationMember: a => a.NeighbourhoodName, memberOptions: opt => opt.MapFrom(a => a.Street.Neighbourhood.Name))
            .ForMember(destinationMember: a => a.CountyName, memberOptions: opt => opt.MapFrom(a => a.Street.Neighbourhood.County.Name))
            .ForMember(destinationMember: a => a.CityName, memberOptions: opt => opt.MapFrom(a => a.Street.Neighbourhood.County.City.Name))
            .ReverseMap();

        CreateMap<Address, GetListAddressListItemDto>()
            .ForMember(destinationMember: a => a.StreetName, memberOptions: opt => opt.MapFrom(a => a.Street.Name))
            .ForMember(destinationMember: a => a.NeighbourhoodName, memberOptions: opt => opt.MapFrom(a => a.Street.Neighbourhood.Name))
            .ForMember(destinationMember: a => a.CountyName, memberOptions: opt => opt.MapFrom(a => a.Street.Neighbourhood.County.Name))
            .ForMember(destinationMember: a => a.CityName, memberOptions: opt => opt.MapFrom(a => a.Street.Neighbourhood.County.City.Name))
            .ReverseMap();

        CreateMap<IPaginate<Address>, GetListResponse<GetListAddressListItemDto>>().ReverseMap();
    }
}