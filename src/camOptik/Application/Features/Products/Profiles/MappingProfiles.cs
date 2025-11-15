using Application.Features.Products.Commands.Create;
using Application.Features.Products.Commands.Delete;
using Application.Features.Products.Commands.Update;
using Application.Features.Products.Queries.GetById;
using Application.Features.Products.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.Products.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateProductCommand, Product>().ReverseMap();
        CreateMap<Product, CreatedProductResponse>().ReverseMap();

        CreateMap<UpdateProductCommand, Product>().ReverseMap();
        CreateMap<Product, UpdatedProductResponse>().ReverseMap();

        CreateMap<DeleteProductCommand, Product>().ReverseMap();
        CreateMap<Product, DeletedProductResponse>().ReverseMap();

        CreateMap<Product, GetByIdProductResponse>()
            .ForMember(destinationMember: p => p.CategoryName, memberOptions: opt => opt.MapFrom(p => p.Category.Name))
            .ForMember(destinationMember: p => p.BrandName, memberOptions: opt => opt.MapFrom(p => p.Brand.Name))
            .ForMember(destinationMember: p => p.AgeSegmentName, memberOptions: opt => opt.MapFrom(p => p.AgeSegment.Name))
            .ForMember(destinationMember: p => p.GenderName, memberOptions: opt => opt.MapFrom(p => p.Gender.Name))
            .ForMember(destinationMember: p => p.CurrencyName, memberOptions: opt => opt.MapFrom(p => p.Currency.Name))
            .ReverseMap();

        CreateMap<Product, GetListProductListItemDto>()
            .ForMember(destinationMember: p => p.CategoryName, memberOptions: opt => opt.MapFrom(p => p.Category.Name))
            .ForMember(destinationMember: p => p.BrandName, memberOptions: opt => opt.MapFrom(p => p.Brand.Name))
            .ForMember(destinationMember: p => p.AgeSegmentName, memberOptions: opt => opt.MapFrom(p => p.AgeSegment.Name))
            .ForMember(destinationMember: p => p.GenderName, memberOptions: opt => opt.MapFrom(p => p.Gender.Name))
            .ForMember(destinationMember: p => p.CurrencyName, memberOptions: opt => opt.MapFrom(p => p.Currency.Name))
            .ReverseMap();

        CreateMap<IPaginate<Product>, GetListResponse<GetListProductListItemDto>>().ReverseMap();
    }
}