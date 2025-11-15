using Application.Features.FrameInfoes.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.FrameInfoes.Rules;

public class FrameInfoBusinessRules : BaseBusinessRules
{
    private readonly IFrameInfoRepository _frameInfoRepository;
    private readonly ILocalizationService _localizationService;

    public FrameInfoBusinessRules(IFrameInfoRepository frameInfoRepository, ILocalizationService localizationService)
    {
        _frameInfoRepository = frameInfoRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, FrameInfoesBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task FrameInfoShouldExistWhenSelected(FrameInfo? frameInfo)
    {
        if (frameInfo == null)
            await throwBusinessException(FrameInfoesBusinessMessages.FrameInfoNotExists);
    }

    public async Task FrameInfoIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        FrameInfo? frameInfo = await _frameInfoRepository.GetAsync(
            predicate: fi => fi.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await FrameInfoShouldExistWhenSelected(frameInfo);
    }
}