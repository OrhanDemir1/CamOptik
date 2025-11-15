using Application.Features.FrameColors.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.FrameColors.Rules;

public class FrameColorBusinessRules : BaseBusinessRules
{
    private readonly IFrameColorRepository _frameColorRepository;
    private readonly ILocalizationService _localizationService;

    public FrameColorBusinessRules(IFrameColorRepository frameColorRepository, ILocalizationService localizationService)
    {
        _frameColorRepository = frameColorRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, FrameColorsBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task FrameColorShouldExistWhenSelected(FrameColor? frameColor)
    {
        if (frameColor == null)
            await throwBusinessException(FrameColorsBusinessMessages.FrameColorNotExists);
    }

    public async Task FrameColorIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        FrameColor? frameColor = await _frameColorRepository.GetAsync(
            predicate: fc => fc.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await FrameColorShouldExistWhenSelected(frameColor);
    }
}