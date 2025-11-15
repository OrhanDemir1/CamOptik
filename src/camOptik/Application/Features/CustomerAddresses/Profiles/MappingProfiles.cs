using Application.Features.CustomerAddresses.Commands.Create;
using Application.Features.CustomerAddresses.Commands.Delete;
using Application.Features.CustomerAddresses.Commands.Update;
using Application.Features.CustomerAddresses.Queries.GetById;
using Application.Features.CustomerAddresses.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.CustomerAddresses.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateCustomerAddressCommand, CustomerAddress>().ReverseMap();
        CreateMap<CustomerAddress, CreatedCustomerAddressResponse>().ReverseMap();

        CreateMap<UpdateCustomerAddressCommand, CustomerAddress>().ReverseMap();
        CreateMap<CustomerAddress, UpdatedCustomerAddressResponse>().ReverseMap();

        CreateMap<DeleteCustomerAddressCommand, CustomerAddress>().ReverseMap();
        CreateMap<CustomerAddress, DeletedCustomerAddressResponse>().ReverseMap();

        CreateMap<CustomerAddress, GetByIdCustomerAddressResponse>()
            .ForMember(destinationMember: ca => ca.CustomerFirstName, memberOptions: opt => opt.MapFrom(ca => ca.Customer.FirstName))
            .ForMember(destinationMember: ca => ca.CustomerLastName, memberOptions: opt => opt.MapFrom(ca => ca.Customer.LastName))
            .ReverseMap();

        CreateMap<CustomerAddress, GetListCustomerAddressListItemDto>()
            .ForMember(destinationMember: ca => ca.CustomerFirstName, memberOptions: opt => opt.MapFrom(ca => ca.Customer.FirstName))
            .ForMember(destinationMember: ca => ca.CustomerLastName, memberOptions: opt => opt.MapFrom(ca => ca.Customer.LastName))
            .ReverseMap();

        CreateMap<IPaginate<CustomerAddress>, GetListResponse<GetListCustomerAddressListItemDto>>().ReverseMap();
    }
}