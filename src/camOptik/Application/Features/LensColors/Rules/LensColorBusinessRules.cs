using Application.Features.LensColors.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.LensColors.Rules;

public class LensColorBusinessRules : BaseBusinessRules
{
    private readonly ILensColorRepository _lensColorRepository;
    private readonly ILocalizationService _localizationService;

    public LensColorBusinessRules(ILensColorRepository lensColorRepository, ILocalizationService localizationService)
    {
        _lensColorRepository = lensColorRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, LensColorsBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task LensColorShouldExistWhenSelected(LensColor? lensColor)
    {
        if (lensColor == null)
            await throwBusinessException(LensColorsBusinessMessages.LensColorNotExists);
    }

    public async Task LensColorIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        LensColor? lensColor = await _lensColorRepository.GetAsync(
            predicate: lc => lc.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await LensColorShouldExistWhenSelected(lensColor);
    }
}