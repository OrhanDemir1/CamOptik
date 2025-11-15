using Application.Features.BrandImages.Commands.Create;
using Application.Features.BrandImages.Commands.Delete;
using Application.Features.BrandImages.Commands.Update;
using Application.Features.BrandImages.Queries.GetById;
using Application.Features.BrandImages.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.BrandImages.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateBrandImageCommand, BrandImage>().ReverseMap();
        CreateMap<BrandImage, CreatedBrandImageResponse>().ReverseMap();

        CreateMap<UpdateBrandImageCommand, BrandImage>().ReverseMap();
        CreateMap<BrandImage, UpdatedBrandImageResponse>().ReverseMap();

        CreateMap<DeleteBrandImageCommand, BrandImage>().ReverseMap();
        CreateMap<BrandImage, DeletedBrandImageResponse>().ReverseMap();

        CreateMap<BrandImage, GetByIdBrandImageResponse>()
            .ForMember(destinationMember: bi => bi.BrandName, memberOptions: opt => opt.MapFrom(bi => bi.Brand.Name))
            .ReverseMap();

        CreateMap<BrandImage, GetListBrandImageListItemDto>()
            .ForMember(destinationMember: bi => bi.BrandName, memberOptions: opt => opt.MapFrom(bi => bi.Brand.Name))
            .ReverseMap();

        CreateMap<IPaginate<BrandImage>, GetListResponse<GetListBrandImageListItemDto>>().ReverseMap();
    }
}