using Application.Features.Customers.Commands.Create;
using Application.Features.Customers.Commands.Delete;
using Application.Features.Customers.Commands.Update;
using Application.Features.Customers.Queries.GetById;
using Application.Features.Customers.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.Customers.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateCustomerCommand, Customer>().ReverseMap();
        CreateMap<Customer, CreatedCustomerResponse>().ReverseMap();

        CreateMap<UpdateCustomerCommand, Customer>().ReverseMap();
        CreateMap<Customer, UpdatedCustomerResponse>().ReverseMap();

        CreateMap<DeleteCustomerCommand, Customer>().ReverseMap();
        CreateMap<Customer, DeletedCustomerResponse>().ReverseMap();

        CreateMap<Customer, GetByIdCustomerResponse>()
             .ForMember(destinationMember: c => c.GenderName, memberOptions: opt => opt.MapFrom(c => c.Gender.Name))
             .ReverseMap();

        CreateMap<Customer, GetListCustomerListItemDto>()
             .ForMember(destinationMember: c => c.GenderName, memberOptions: opt => opt.MapFrom(c => c.Gender.Name))
             .ReverseMap();

        CreateMap<IPaginate<Customer>, GetListResponse<GetListCustomerListItemDto>>().ReverseMap();
    }
}