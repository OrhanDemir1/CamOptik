using Application.Features.AgeSegments.Commands.Create;
using Application.Features.AgeSegments.Commands.Delete;
using Application.Features.AgeSegments.Commands.Update;
using Application.Features.AgeSegments.Queries.GetById;
using Application.Features.AgeSegments.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.AgeSegments.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateAgeSegmentCommand, AgeSegment>().ReverseMap();
        CreateMap<AgeSegment, CreatedAgeSegmentResponse>().ReverseMap();

        CreateMap<UpdateAgeSegmentCommand, AgeSegment>().ReverseMap();
        CreateMap<AgeSegment, UpdatedAgeSegmentResponse>().ReverseMap();

        CreateMap<DeleteAgeSegmentCommand, AgeSegment>().ReverseMap();
        CreateMap<AgeSegment, DeletedAgeSegmentResponse>().ReverseMap();

        CreateMap<AgeSegment, GetByIdAgeSegmentResponse>().ReverseMap();

        CreateMap<AgeSegment, GetListAgeSegmentListItemDto>().ReverseMap();
        CreateMap<IPaginate<AgeSegment>, GetListResponse<GetListAgeSegmentListItemDto>>().ReverseMap();
    }
}