using Application.Features.Currencies.Commands.Create;
using Application.Features.Currencies.Commands.Delete;
using Application.Features.Currencies.Commands.Update;
using Application.Features.Currencies.Queries.GetById;
using Application.Features.Currencies.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.Currencies.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateCurrencyCommand, Currency>().ReverseMap();
        CreateMap<Currency, CreatedCurrencyResponse>().ReverseMap();

        CreateMap<UpdateCurrencyCommand, Currency>().ReverseMap();
        CreateMap<Currency, UpdatedCurrencyResponse>().ReverseMap();

        CreateMap<DeleteCurrencyCommand, Currency>().ReverseMap();
        CreateMap<Currency, DeletedCurrencyResponse>().ReverseMap();

        CreateMap<Currency, GetByIdCurrencyResponse>().ReverseMap();

        CreateMap<Currency, GetListCurrencyListItemDto>().ReverseMap();
        CreateMap<IPaginate<Currency>, GetListResponse<GetListCurrencyListItemDto>>().ReverseMap();
    }
}