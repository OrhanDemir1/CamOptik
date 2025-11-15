using Application.Features.Currencies.Constants;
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

namespace Application.Features.Currencies.Commands.Delete;

public class DeleteCurrencyCommand : IRequest<DeletedCurrencyResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public int Id { get; set; }

    public string[] Roles => [Admin, Write, CurrenciesOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCurrencies"];

    public class DeleteCurrencyCommandHandler : IRequestHandler<DeleteCurrencyCommand, DeletedCurrencyResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICurrencyRepository _currencyRepository;
        private readonly CurrencyBusinessRules _currencyBusinessRules;

        public DeleteCurrencyCommandHandler(IMapper mapper, ICurrencyRepository currencyRepository,
                                         CurrencyBusinessRules currencyBusinessRules)
        {
            _mapper = mapper;
            _currencyRepository = currencyRepository;
            _currencyBusinessRules = currencyBusinessRules;
        }

        public async Task<DeletedCurrencyResponse> Handle(DeleteCurrencyCommand request, CancellationToken cancellationToken)
        {
            Currency? currency = await _currencyRepository.GetAsync(predicate: c => c.Id == request.Id, cancellationToken: cancellationToken);
            await _currencyBusinessRules.CurrencyShouldExistWhenSelected(currency);

            await _currencyRepository.DeleteAsync(currency!);

            DeletedCurrencyResponse response = _mapper.Map<DeletedCurrencyResponse>(currency);
            return response;
        }
    }
}