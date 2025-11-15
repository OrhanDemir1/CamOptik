using Application.Features.ProductImages.Commands.Create;
using Application.Features.ProductImages.Commands.Delete;
using Application.Features.ProductImages.Commands.Update;
using Application.Features.ProductImages.Queries.GetById;
using Application.Features.ProductImages.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.ProductImages.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateProductImageCommand, ProductImage>().ReverseMap();
        CreateMap<ProductImage, CreatedProductImageResponse>().ReverseMap();

        CreateMap<UpdateProductImageCommand, ProductImage>().ReverseMap();
        CreateMap<ProductImage, UpdatedProductImageResponse>().ReverseMap();

        CreateMap<DeleteProductImageCommand, ProductImage>().ReverseMap();
        CreateMap<ProductImage, DeletedProductImageResponse>().ReverseMap();

        CreateMap<ProductImage, GetByIdProductImageResponse>()
            .ForMember(destinationMember: pi => pi.ProductName, memberOptions: opt => opt.MapFrom(pi => pi.Product.Name))
            .ReverseMap();

        CreateMap<ProductImage, GetListProductImageListItemDto>()
            .ForMember(destinationMember: pi => pi.ProductName, memberOptions: opt => opt.MapFrom(pi => pi.Product.Name))
            .ReverseMap();

        CreateMap<IPaginate<ProductImage>, GetListResponse<GetListProductImageListItemDto>>().ReverseMap();
    }
}