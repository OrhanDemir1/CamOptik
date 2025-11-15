using Application.Features.FrameShapes.Commands.Create;
using Application.Features.FrameShapes.Commands.Delete;
using Application.Features.FrameShapes.Commands.Update;
using Application.Features.FrameShapes.Queries.GetById;
using Application.Features.FrameShapes.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.FrameShapes.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateFrameShapeCommand, FrameShape>().ReverseMap();
        CreateMap<FrameShape, CreatedFrameShapeResponse>().ReverseMap();

        CreateMap<UpdateFrameShapeCommand, FrameShape>().ReverseMap();
        CreateMap<FrameShape, UpdatedFrameShapeResponse>().ReverseMap();

        CreateMap<DeleteFrameShapeCommand, FrameShape>().ReverseMap();
        CreateMap<FrameShape, DeletedFrameShapeResponse>().ReverseMap();

        CreateMap<FrameShape, GetByIdFrameShapeResponse>().ReverseMap();

        CreateMap<FrameShape, GetListFrameShapeListItemDto>().ReverseMap();
        CreateMap<IPaginate<FrameShape>, GetListResponse<GetListFrameShapeListItemDto>>().ReverseMap();
    }
}