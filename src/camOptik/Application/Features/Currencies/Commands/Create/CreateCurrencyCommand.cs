using Application.Features.Currencies.Constants;
using Application.Features.Currencies.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.Currencies.Constants.CurrenciesOperationClaims;

namespace Application.Features.Currencies.Commands.Create;

public class CreateCurrencyCommand : IRequest<CreatedCurrencyResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required string Name { get; set; }
    public required string Symbol { get; set; }

    public string[] Roles => [Admin, Write, CurrenciesOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCurrencies"];

    public class CreateCurrencyCommandHandler : IRequestHandler<CreateCurrencyCommand, CreatedCurrencyResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICurrencyRepository _currencyRepository;
        private readonly CurrencyBusinessRules _currencyBusinessRules;

        public CreateCurrencyCommandHandler(IMapper mapper, ICurrencyRepository currencyRepository,
                                         CurrencyBusinessRules currencyBusinessRules)
        {
            _mapper = mapper;
            _currencyRepository = currencyRepository;
            _currencyBusinessRules = currencyBusinessRules;
        }

        public async Task<CreatedCurrencyResponse> Handle(CreateCurrencyCommand request, CancellationToken cancellationToken)
        {
            Currency currency = _mapper.Map<Currency>(request);

            await _currencyRepository.AddAsync(currency);

            CreatedCurrencyResponse response = _mapper.Map<CreatedCurrencyResponse>(currency);
            return response;
        }
    }
}