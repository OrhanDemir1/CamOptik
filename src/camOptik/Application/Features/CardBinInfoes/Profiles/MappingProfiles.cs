using Application.Features.CardBinInfoes.Commands.Create;
using Application.Features.CardBinInfoes.Commands.Delete;
using Application.Features.CardBinInfoes.Commands.Update;
using Application.Features.CardBinInfoes.Queries.GetById;
using Application.Features.CardBinInfoes.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.CardBinInfoes.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateCardBinInfoCommand, CardBinInfo>().ReverseMap();
        CreateMap<CardBinInfo, CreatedCardBinInfoResponse>().ReverseMap();

        CreateMap<UpdateCardBinInfoCommand, CardBinInfo>().ReverseMap();
        CreateMap<CardBinInfo, UpdatedCardBinInfoResponse>().ReverseMap();

        CreateMap<DeleteCardBinInfoCommand, CardBinInfo>().ReverseMap();
        CreateMap<CardBinInfo, DeletedCardBinInfoResponse>().ReverseMap();

        CreateMap<CardBinInfo, GetByIdCardBinInfoResponse>().ReverseMap();

        CreateMap<CardBinInfo, GetListCardBinInfoListItemDto>().ReverseMap();
        CreateMap<IPaginate<CardBinInfo>, GetListResponse<GetListCardBinInfoListItemDto>>().ReverseMap();
    }
}