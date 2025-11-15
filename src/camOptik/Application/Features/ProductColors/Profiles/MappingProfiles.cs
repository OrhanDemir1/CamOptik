using Application.Features.ProductColors.Commands.Create;
using Application.Features.ProductColors.Commands.Delete;
using Application.Features.ProductColors.Commands.Update;
using Application.Features.ProductColors.Queries.GetById;
using Application.Features.ProductColors.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.ProductColors.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateProductColorCommand, ProductColor>().ReverseMap();
        CreateMap<ProductColor, CreatedProductColorResponse>().ReverseMap();

        CreateMap<UpdateProductColorCommand, ProductColor>().ReverseMap();
        CreateMap<ProductColor, UpdatedProductColorResponse>().ReverseMap();

        CreateMap<DeleteProductColorCommand, ProductColor>().ReverseMap();
        CreateMap<ProductColor, DeletedProductColorResponse>().ReverseMap();

        CreateMap<ProductColor, GetByIdProductColorResponse>()
            .ForMember(destinationMember: pc => pc.ColorName, memberOptions: opt => opt.MapFrom(pc => pc.Color.Name))
            .ReverseMap();

        CreateMap<ProductColor, GetListProductColorListItemDto>()
            .ForMember(destinationMember: pc => pc.ColorName, memberOptions: opt => opt.MapFrom(pc => pc.Color.Name))
            .ReverseMap();

        CreateMap<IPaginate<ProductColor>, GetListResponse<GetListProductColorListItemDto>>().ReverseMap();
    }
}