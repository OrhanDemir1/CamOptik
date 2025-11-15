using Application.Features.Colors.Commands.Create;
using Application.Features.Colors.Commands.Delete;
using Application.Features.Colors.Commands.Update;
using Application.Features.Colors.Queries.GetById;
using Application.Features.Colors.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.Colors.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateColorCommand, Color>().ReverseMap();
        CreateMap<Color, CreatedColorResponse>().ReverseMap();

        CreateMap<UpdateColorCommand, Color>().ReverseMap();
        CreateMap<Color, UpdatedColorResponse>().ReverseMap();

        CreateMap<DeleteColorCommand, Color>().ReverseMap();
        CreateMap<Color, DeletedColorResponse>().ReverseMap();

        CreateMap<Color, GetByIdColorResponse>().ReverseMap();

        CreateMap<Color, GetListColorListItemDto>().ReverseMap();
        CreateMap<IPaginate<Color>, GetListResponse<GetListColorListItemDto>>().ReverseMap();
    }
}