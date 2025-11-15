using Application.Features.CartItems.Commands.Create;
using Application.Features.CartItems.Commands.Delete;
using Application.Features.CartItems.Commands.Update;
using Application.Features.CartItems.Queries.GetById;
using Application.Features.CartItems.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.CartItems.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateCartItemCommand, CartItem>().ReverseMap();
        CreateMap<CartItem, CreatedCartItemResponse>().ReverseMap();

        CreateMap<UpdateCartItemCommand, CartItem>().ReverseMap();
        CreateMap<CartItem, UpdatedCartItemResponse>().ReverseMap();

        CreateMap<DeleteCartItemCommand, CartItem>().ReverseMap();
        CreateMap<CartItem, DeletedCartItemResponse>().ReverseMap();

        CreateMap<CartItem, GetByIdCartItemResponse>()
            .ForMember(destinationMember: ci => ci.ProductName, memberOptions: opt => opt.MapFrom(ci => ci.Product.Name))
            .ForMember(destinationMember: ci => ci.ProductPrice, memberOptions: opt => opt.MapFrom(ci => ci.Product.Price))
            .ReverseMap();

        CreateMap<CartItem, GetListCartItemListItemDto>()
            .ForMember(destinationMember: ci => ci.ProductName, memberOptions: opt => opt.MapFrom(ci => ci.Product.Name))
            .ForMember(destinationMember: ci => ci.ProductPrice, memberOptions: opt => opt.MapFrom(ci => ci.Product.Price))
            .ReverseMap();

        CreateMap<IPaginate<CartItem>, GetListResponse<GetListCartItemListItemDto>>().ReverseMap();
    }
}