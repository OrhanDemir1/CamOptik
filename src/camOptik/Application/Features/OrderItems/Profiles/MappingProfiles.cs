using Application.Features.OrderItems.Commands.Create;
using Application.Features.OrderItems.Commands.Delete;
using Application.Features.OrderItems.Commands.Update;
using Application.Features.OrderItems.Queries.GetById;
using Application.Features.OrderItems.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.OrderItems.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateOrderItemCommand, OrderItem>().ReverseMap();
        CreateMap<OrderItem, CreatedOrderItemResponse>().ReverseMap();

        CreateMap<UpdateOrderItemCommand, OrderItem>().ReverseMap();
        CreateMap<OrderItem, UpdatedOrderItemResponse>().ReverseMap();

        CreateMap<DeleteOrderItemCommand, OrderItem>().ReverseMap();
        CreateMap<OrderItem, DeletedOrderItemResponse>().ReverseMap();

        CreateMap<OrderItem, GetByIdOrderItemResponse>()
            .ForMember(destinationMember: oi => oi.ProductName, memberOptions: opt => opt.MapFrom(oi => oi.Product.Name))
            .ReverseMap();

        CreateMap<OrderItem, GetListOrderItemListItemDto>()
            .ForMember(destinationMember: oi => oi.ProductName, memberOptions: opt => opt.MapFrom(oi => oi.Product.Name))
            .ReverseMap();

        CreateMap<IPaginate<OrderItem>, GetListResponse<GetListOrderItemListItemDto>>().ReverseMap();
    }
}