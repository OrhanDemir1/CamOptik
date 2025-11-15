using Application.Features.ProductDetailProperties.Commands.Create;
using Application.Features.ProductDetailProperties.Commands.Delete;
using Application.Features.ProductDetailProperties.Commands.Update;
using Application.Features.ProductDetailProperties.Queries.GetById;
using Application.Features.ProductDetailProperties.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.ProductDetailProperties.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateProductDetailPropertyCommand, ProductDetailProperty>();
        CreateMap<ProductDetailProperty, CreatedProductDetailPropertyResponse>();

        CreateMap<UpdateProductDetailPropertyCommand, ProductDetailProperty>();
        CreateMap<ProductDetailProperty, UpdatedProductDetailPropertyResponse>();

        CreateMap<DeleteProductDetailPropertyCommand, ProductDetailProperty>();
        CreateMap<ProductDetailProperty, DeletedProductDetailPropertyResponse>();

        CreateMap<ProductDetailProperty, GetByIdProductDetailPropertyResponse>();

        CreateMap<ProductDetailProperty, GetListProductDetailPropertyListItemDto>();
        CreateMap<IPaginate<ProductDetailProperty>, GetListResponse<GetListProductDetailPropertyListItemDto>>();
    }
}