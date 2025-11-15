using Application.Features.FrameColors.Commands.Create;
using Application.Features.FrameColors.Commands.Delete;
using Application.Features.FrameColors.Commands.Update;
using Application.Features.FrameColors.Queries.GetById;
using Application.Features.FrameColors.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.FrameColors.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateFrameColorCommand, FrameColor>().ReverseMap();
        CreateMap<FrameColor, CreatedFrameColorResponse>().ReverseMap();

        CreateMap<UpdateFrameColorCommand, FrameColor>().ReverseMap();
        CreateMap<FrameColor, UpdatedFrameColorResponse>().ReverseMap();

        CreateMap<DeleteFrameColorCommand, FrameColor>().ReverseMap();
        CreateMap<FrameColor, DeletedFrameColorResponse>().ReverseMap();

        CreateMap<FrameColor, GetByIdFrameColorResponse>()
             .ForMember(destinationMember: fc => fc.ColorName, memberOptions: opt => opt.MapFrom(fc => fc.Color.Name))
             .ReverseMap();

        CreateMap<FrameColor, GetListFrameColorListItemDto>()
             .ForMember(destinationMember: fc => fc.ColorName, memberOptions: opt => opt.MapFrom(fc => fc.Color.Name))
             .ReverseMap();

        CreateMap<IPaginate<FrameColor>, GetListResponse<GetListFrameColorListItemDto>>().ReverseMap();
    }
}