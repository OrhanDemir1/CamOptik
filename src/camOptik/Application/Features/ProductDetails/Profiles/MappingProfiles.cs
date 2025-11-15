using Application.Features.ProductDetails.Commands.Create;
using Application.Features.ProductDetails.Commands.Delete;
using Application.Features.ProductDetails.Commands.Update;
using Application.Features.ProductDetails.Queries.GetById;
using Application.Features.ProductDetails.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.ProductDetails.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateProductDetailCommand, ProductDetail>().ReverseMap();
        CreateMap<ProductDetail, CreatedProductDetailResponse>().ReverseMap();

        CreateMap<UpdateProductDetailCommand, ProductDetail>().ReverseMap();
        CreateMap<ProductDetail, UpdatedProductDetailResponse>().ReverseMap();

        CreateMap<DeleteProductDetailCommand, ProductDetail>().ReverseMap();
        CreateMap<ProductDetail, DeletedProductDetailResponse>().ReverseMap();

        CreateMap<ProductDetail, GetByIdProductDetailResponse>()
            .ForMember(destinationMember: pd => pd.ProductName, memberOptions: opt => opt.MapFrom(pd => pd.Product.Name))
            .ForMember(destinationMember: pd => pd.ModelNumber, memberOptions: opt => opt.MapFrom(pd => pd.Model.Number))
            .ForMember(destinationMember: pd => pd.ProductColorName, memberOptions: opt => opt.MapFrom(pd => pd.ProductColor.Color.Name))
            .ForMember(destinationMember: pd => pd.LensInfoColorName, memberOptions: opt => opt.MapFrom(pd => pd.LensInfo.LensColor.Color.Name))
            .ForMember(destinationMember: pd => pd.LensInfoMaterialName, memberOptions: opt => opt.MapFrom(pd => pd.LensInfo.LensMaterial.Material.Name))
            .ForMember(destinationMember: pd => pd.LensInfoSize, memberOptions: opt => opt.MapFrom(pd => pd.LensInfo.Size))
            .ForMember(destinationMember: pd => pd.LensInfoMeasurement, memberOptions: opt => opt.MapFrom(pd => pd.LensInfo.Measurement))
            .ForMember(destinationMember: pd => pd.FrameInfoColorName, memberOptions: opt => opt.MapFrom(pd => pd.FrameInfo.FrameColor.Color.Name))
            .ForMember(destinationMember: pd => pd.FrameInfoShapeName, memberOptions: opt => opt.MapFrom(pd => pd.FrameInfo.FrameShape.Name))
            .ForMember(destinationMember: pd => pd.FrameInfoMaterialName, memberOptions: opt => opt.MapFrom(pd => pd.FrameInfo.FrameMaterial.Material.Name))
            .ForMember(destinationMember: pd => pd.OriginName, memberOptions: opt => opt.MapFrom(pd => pd.Origin.Name))
            .ReverseMap();

        CreateMap<ProductDetail, GetListProductDetailListItemDto>()
            .ForMember(destinationMember: pd => pd.ProductName, memberOptions: opt => opt.MapFrom(pd => pd.Product.Name))
            .ForMember(destinationMember: pd => pd.ModelNumber, memberOptions: opt => opt.MapFrom(pd => pd.Model.Number))
            .ForMember(destinationMember: pd => pd.ProductColorName, memberOptions: opt => opt.MapFrom(pd => pd.ProductColor.Color.Name))
            .ForMember(destinationMember: pd => pd.LensInfoColorName, memberOptions: opt => opt.MapFrom(pd => pd.LensInfo.LensColor.Color.Name))
            .ForMember(destinationMember: pd => pd.LensInfoMaterialName, memberOptions: opt => opt.MapFrom(pd => pd.LensInfo.LensMaterial.Material.Name))
            .ForMember(destinationMember: pd => pd.LensInfoSize, memberOptions: opt => opt.MapFrom(pd => pd.LensInfo.Size))
            .ForMember(destinationMember: pd => pd.LensInfoMeasurement, memberOptions: opt => opt.MapFrom(pd => pd.LensInfo.Measurement))
            .ForMember(destinationMember: pd => pd.FrameInfoColorName, memberOptions: opt => opt.MapFrom(pd => pd.FrameInfo.FrameColor.Color.Name))
            .ForMember(destinationMember: pd => pd.FrameInfoShapeName, memberOptions: opt => opt.MapFrom(pd => pd.FrameInfo.FrameShape.Name))
            .ForMember(destinationMember: pd => pd.FrameInfoMaterialName, memberOptions: opt => opt.MapFrom(pd => pd.FrameInfo.FrameMaterial.Material.Name))
            .ForMember(destinationMember: pd => pd.OriginName, memberOptions: opt => opt.MapFrom(pd => pd.Origin.Name))
            .ReverseMap();

        CreateMap<IPaginate<ProductDetail>, GetListResponse<GetListProductDetailListItemDto>>().ReverseMap();
    }
}