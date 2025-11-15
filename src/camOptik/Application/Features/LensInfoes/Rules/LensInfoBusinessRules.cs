using Application.Features.LensInfoes.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.LensInfoes.Rules;

public class LensInfoBusinessRules : BaseBusinessRules
{
    private readonly ILensInfoRepository _lensInfoRepository;
    private readonly ILocalizationService _localizationService;

    public LensInfoBusinessRules(ILensInfoRepository lensInfoRepository, ILocalizationService localizationService)
    {
        _lensInfoRepository = lensInfoRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, LensInfoesBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task LensInfoShouldExistWhenSelected(LensInfo? lensInfo)
    {
        if (lensInfo == null)
            await throwBusinessException(LensInfoesBusinessMessages.LensInfoNotExists);
    }

    public async Task LensInfoIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        LensInfo? lensInfo = await _lensInfoRepository.GetAsync(
            predicate: li => li.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await LensInfoShouldExistWhenSelected(lensInfo);
    }
}