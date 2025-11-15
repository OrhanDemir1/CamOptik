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

namespace Application.Features.Currencies.Commands.Update;

public class UpdateCurrencyCommand : IRequest<UpdatedCurrencyResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Symbol { get; set; }

    public string[] Roles => [Admin, Write, CurrenciesOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCurrencies"];

    public class UpdateCurrencyCommandHandler : IRequestHandler<UpdateCurrencyCommand, UpdatedCurrencyResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICurrencyRepository _currencyRepository;
        private readonly CurrencyBusinessRules _currencyBusinessRules;

        public UpdateCurrencyCommandHandler(IMapper mapper, ICurrencyRepository currencyRepository,
                                         CurrencyBusinessRules currencyBusinessRules)
        {
            _mapper = mapper;
            _currencyRepository = currencyRepository;
            _currencyBusinessRules = currencyBusinessRules;
        }

        public async Task<UpdatedCurrencyResponse> Handle(UpdateCurrencyCommand request, CancellationToken cancellationToken)
        {
            Currency? currency = await _currencyRepository.GetAsync(predicate: c => c.Id == request.Id, cancellationToken: cancellationToken);
            await _currencyBusinessRules.CurrencyShouldExistWhenSelected(currency);
            currency = _mapper.Map(request, currency);

            await _currencyRepository.UpdateAsync(currency!);

            UpdatedCurrencyResponse response = _mapper.Map<UpdatedCurrencyResponse>(currency);
            return response;
        }
    }
}