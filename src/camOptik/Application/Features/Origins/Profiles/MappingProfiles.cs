using Application.Features.Origins.Commands.Create;
using Application.Features.Origins.Commands.Delete;
using Application.Features.Origins.Commands.Update;
using Application.Features.Origins.Queries.GetById;
using Application.Features.Origins.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.Origins.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateOriginCommand, Origin>().ReverseMap();
        CreateMap<Origin, CreatedOriginResponse>().ReverseMap();

        CreateMap<UpdateOriginCommand, Origin>().ReverseMap();
        CreateMap<Origin, UpdatedOriginResponse>().ReverseMap();

        CreateMap<DeleteOriginCommand, Origin>().ReverseMap();
        CreateMap<Origin, DeletedOriginResponse>().ReverseMap();

        CreateMap<Origin, GetByIdOriginResponse>().ReverseMap();

        CreateMap<Origin, GetListOriginListItemDto>().ReverseMap();
        CreateMap<IPaginate<Origin>, GetListResponse<GetListOriginListItemDto>>().ReverseMap();
    }
}