using Application.Features.CardBinInfoes.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.CardBinInfoes.Rules;

public class CardBinInfoBusinessRules : BaseBusinessRules
{
    private readonly ICardBinInfoRepository _cardBinInfoRepository;
    private readonly ILocalizationService _localizationService;

    public CardBinInfoBusinessRules(ICardBinInfoRepository cardBinInfoRepository, ILocalizationService localizationService)
    {
        _cardBinInfoRepository = cardBinInfoRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, CardBinInfoesBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task CardBinInfoShouldExistWhenSelected(CardBinInfo? cardBinInfo)
    {
        if (cardBinInfo == null)
            await throwBusinessException(CardBinInfoesBusinessMessages.CardBinInfoNotExists);
    }

    public async Task CardBinInfoIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        CardBinInfo? cardBinInfo = await _cardBinInfoRepository.GetAsync(
            predicate: cbi => cbi.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await CardBinInfoShouldExistWhenSelected(cardBinInfo);
    }
}