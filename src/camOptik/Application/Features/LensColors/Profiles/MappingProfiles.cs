using Application.Features.LensColors.Commands.Create;
using Application.Features.LensColors.Commands.Delete;
using Application.Features.LensColors.Commands.Update;
using Application.Features.LensColors.Queries.GetById;
using Application.Features.LensColors.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.LensColors.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateLensColorCommand, LensColor>().ReverseMap();
        CreateMap<LensColor, CreatedLensColorResponse>().ReverseMap();

        CreateMap<UpdateLensColorCommand, LensColor>().ReverseMap();
        CreateMap<LensColor, UpdatedLensColorResponse>().ReverseMap();

        CreateMap<DeleteLensColorCommand, LensColor>().ReverseMap();
        CreateMap<LensColor, DeletedLensColorResponse>().ReverseMap();

        CreateMap<LensColor, GetByIdLensColorResponse>()
            .ForMember(destinationMember: c => c.ColorName, memberOptions: opt => opt.MapFrom(c => c.Color.Name))
            .ReverseMap();

        CreateMap<LensColor, GetListLensColorListItemDto>()
            .ForMember(destinationMember: c => c.ColorName, memberOptions: opt => opt.MapFrom(c => c.Color.Name))
            .ReverseMap();

        CreateMap<IPaginate<LensColor>, GetListResponse<GetListLensColorListItemDto>>().ReverseMap();
    }
}