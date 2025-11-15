using Application.Features.ProductDegrades.Commands.Create;
using Application.Features.ProductDegrades.Commands.Delete;
using Application.Features.ProductDegrades.Commands.Update;
using Application.Features.ProductDegrades.Queries.GetById;
using Application.Features.ProductDegrades.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.ProductDegrades.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateProductDegradeCommand, ProductDegrade>().ReverseMap();
        CreateMap<ProductDegrade, CreatedProductDegradeResponse>().ReverseMap();

        CreateMap<UpdateProductDegradeCommand, ProductDegrade>().ReverseMap();
        CreateMap<ProductDegrade, UpdatedProductDegradeResponse>().ReverseMap();

        CreateMap<DeleteProductDegradeCommand, ProductDegrade>().ReverseMap();
        CreateMap<ProductDegrade, DeletedProductDegradeResponse>().ReverseMap();

        CreateMap<ProductDegrade, GetByIdProductDegradeResponse>()
            .ForMember(destinationMember: pd => pd.ProductName, memberOptions: opt => opt.MapFrom(pd => pd.ProductDetail.Product.Name))
            .ReverseMap();

        CreateMap<ProductDegrade, GetListProductDegradeListItemDto>()
            .ForMember(destinationMember: pd => pd.ProductName, memberOptions: opt => opt.MapFrom(pd => pd.ProductDetail.Product.Name))
            .ReverseMap();

        CreateMap<IPaginate<ProductDegrade>, GetListResponse<GetListProductDegradeListItemDto>>().ReverseMap();
    }
}