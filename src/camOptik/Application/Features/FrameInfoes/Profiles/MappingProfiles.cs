using Application.Features.FrameInfoes.Commands.Create;
using Application.Features.FrameInfoes.Commands.Delete;
using Application.Features.FrameInfoes.Commands.Update;
using Application.Features.FrameInfoes.Queries.GetById;
using Application.Features.FrameInfoes.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.FrameInfoes.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateFrameInfoCommand, FrameInfo>().ReverseMap();
        CreateMap<FrameInfo, CreatedFrameInfoResponse>().ReverseMap();

        CreateMap<UpdateFrameInfoCommand, FrameInfo>().ReverseMap();
        CreateMap<FrameInfo, UpdatedFrameInfoResponse>().ReverseMap();

        CreateMap<DeleteFrameInfoCommand, FrameInfo>().ReverseMap();
        CreateMap<FrameInfo, DeletedFrameInfoResponse>().ReverseMap();

        CreateMap<FrameInfo, GetByIdFrameInfoResponse>()
             .ForMember(destinationMember: fi => fi.FrameMaterialName, memberOptions: opt => opt.MapFrom(fi => fi.FrameMaterial.Material.Name))
             .ForMember(destinationMember: fi => fi.FrameShapeName, memberOptions: opt => opt.MapFrom(fi => fi.FrameShape.Name))
             .ForMember(destinationMember: fi => fi.FrameColorName, memberOptions: opt => opt.MapFrom(fi => fi.FrameColor.Color.Name))
             .ReverseMap();

        CreateMap<FrameInfo, GetListFrameInfoListItemDto>()
             .ForMember(destinationMember: fi => fi.FrameMaterialName, memberOptions: opt => opt.MapFrom(fi => fi.FrameMaterial.Material.Name))
             .ForMember(destinationMember: fi => fi.FrameShapeName, memberOptions: opt => opt.MapFrom(fi => fi.FrameShape.Name))
             .ForMember(destinationMember: fi => fi.FrameColorName, memberOptions: opt => opt.MapFrom(fi => fi.FrameColor.Color.Name))
             .ReverseMap();

        CreateMap<IPaginate<FrameInfo>, GetListResponse<GetListFrameInfoListItemDto>>().ReverseMap();
    }
}