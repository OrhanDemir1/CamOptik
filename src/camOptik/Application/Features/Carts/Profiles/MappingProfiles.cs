using Application.Features.Carts.Commands.Create;
using Application.Features.Carts.Commands.Delete;
using Application.Features.Carts.Commands.Update;
using Application.Features.Carts.Queries.GetById;
using Application.Features.Carts.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.Carts.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateCartCommand, Cart>().ReverseMap();
        CreateMap<Cart, CreatedCartResponse>().ReverseMap();

        CreateMap<UpdateCartCommand, Cart>().ReverseMap();
        CreateMap<Cart, UpdatedCartResponse>().ReverseMap();

        CreateMap<DeleteCartCommand, Cart>().ReverseMap();
        CreateMap<Cart, DeletedCartResponse>().ReverseMap();

        CreateMap<Cart, GetByIdCartResponse>()
            .ForMember(destinationMember: c => c.CustomerFirstName, memberOptions: opt => opt.MapFrom(c => c.Customer.FirstName))
            .ForMember(destinationMember: c => c.CustomerLastName, memberOptions: opt => opt.MapFrom(c => c.Customer.LastName))
            .ReverseMap();

        CreateMap<Cart, GetListCartListItemDto>()
            .ForMember(destinationMember: c => c.CustomerFirstName, memberOptions: opt => opt.MapFrom(c => c.Customer.FirstName))
            .ForMember(destinationMember: c => c.CustomerLastName, memberOptions: opt => opt.MapFrom(c => c.Customer.LastName))
            .ReverseMap();

        CreateMap<IPaginate<Cart>, GetListResponse<GetListCartListItemDto>>().ReverseMap();
    }
}