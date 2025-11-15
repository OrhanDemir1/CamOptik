using Application.Features.Currencies.Constants;
using Application.Features.Currencies.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.Currencies.Constants.CurrenciesOperationClaims;

namespace Application.Features.Currencies.Queries.GetById;

public class GetByIdCurrencyQuery : IRequest<GetByIdCurrencyResponse>, ISecuredRequest
{
    public int Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdCurrencyQueryHandler : IRequestHandler<GetByIdCurrencyQuery, GetByIdCurrencyResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICurrencyRepository _currencyRepository;
        private readonly CurrencyBusinessRules _currencyBusinessRules;

        public GetByIdCurrencyQueryHandler(IMapper mapper, ICurrencyRepository currencyRepository, CurrencyBusinessRules currencyBusinessRules)
        {
            _mapper = mapper;
            _currencyRepository = currencyRepository;
            _currencyBusinessRules = currencyBusinessRules;
        }

        public async Task<GetByIdCurrencyResponse> Handle(GetByIdCurrencyQuery request, CancellationToken cancellationToken)
        {
            Currency? currency = await _currencyRepository.GetAsync(predicate: c => c.Id == request.Id, cancellationToken: cancellationToken);
            await _currencyBusinessRules.CurrencyShouldExistWhenSelected(currency);

            GetByIdCurrencyResponse response = _mapper.Map<GetByIdCurrencyResponse>(currency);
            return response;
        }
    }
}