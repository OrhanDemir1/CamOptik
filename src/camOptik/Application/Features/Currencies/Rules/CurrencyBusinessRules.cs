using Application.Features.Currencies.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.Currencies.Rules;

public class CurrencyBusinessRules : BaseBusinessRules
{
    private readonly ICurrencyRepository _currencyRepository;
    private readonly ILocalizationService _localizationService;

    public CurrencyBusinessRules(ICurrencyRepository currencyRepository, ILocalizationService localizationService)
    {
        _currencyRepository = currencyRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, CurrenciesBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task CurrencyShouldExistWhenSelected(Currency? currency)
    {
        if (currency == null)
            await throwBusinessException(CurrenciesBusinessMessages.CurrencyNotExists);
    }

    public async Task CurrencyIdShouldExistWhenSelected(int id, CancellationToken cancellationToken)
    {
        Currency? currency = await _currencyRepository.GetAsync(
            predicate: c => c.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await CurrencyShouldExistWhenSelected(currency);
    }
}