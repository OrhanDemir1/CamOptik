using Application.Features.Currencies.Constants;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using MediatR;
using static Application.Features.Currencies.Constants.CurrenciesOperationClaims;

namespace Application.Features.Currencies.Queries.GetList;

public class GetListCurrencyQuery : IRequest<GetListResponse<GetListCurrencyListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListCurrencies({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetCurrencies";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListCurrencyQueryHandler : IRequestHandler<GetListCurrencyQuery, GetListResponse<GetListCurrencyListItemDto>>
    {
        private readonly ICurrencyRepository _currencyRepository;
        private readonly IMapper _mapper;

        public GetListCurrencyQueryHandler(ICurrencyRepository currencyRepository, IMapper mapper)
        {
            _currencyRepository = currencyRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListCurrencyListItemDto>> Handle(GetListCurrencyQuery request, CancellationToken cancellationToken)
        {
            IPaginate<Currency> currencies = await _currencyRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize, 
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListCurrencyListItemDto> response = _mapper.Map<GetListResponse<GetListCurrencyListItemDto>>(currencies);
            return response;
        }
    }
}