using Application.Features.ProductUserInfoes.Commands.Create;
using Application.Features.ProductUserInfoes.Commands.Delete;
using Application.Features.ProductUserInfoes.Commands.Update;
using Application.Features.ProductUserInfoes.Queries.GetById;
using Application.Features.ProductUserInfoes.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.ProductUserInfoes.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateProductUserInfoCommand, ProductUserInfo>().ReverseMap();
        CreateMap<ProductUserInfo, CreatedProductUserInfoResponse>().ReverseMap();

        CreateMap<UpdateProductUserInfoCommand, ProductUserInfo>().ReverseMap();
        CreateMap<ProductUserInfo, UpdatedProductUserInfoResponse>().ReverseMap();

        CreateMap<DeleteProductUserInfoCommand, ProductUserInfo>().ReverseMap();
        CreateMap<ProductUserInfo, DeletedProductUserInfoResponse>().ReverseMap();

        CreateMap<ProductUserInfo, GetByIdProductUserInfoResponse>()
            .ForMember(destinationMember: pui => pui.ProductName, memberOptions: opt => opt.MapFrom(pui => pui.Product.Name))
            .ReverseMap();

        CreateMap<ProductUserInfo, GetListProductUserInfoListItemDto>()
            .ForMember(destinationMember: pui => pui.ProductName, memberOptions: opt => opt.MapFrom(pui => pui.Product.Name))
            .ReverseMap();

        CreateMap<IPaginate<ProductUserInfo>, GetListResponse<GetListProductUserInfoListItemDto>>().ReverseMap();
    }
}