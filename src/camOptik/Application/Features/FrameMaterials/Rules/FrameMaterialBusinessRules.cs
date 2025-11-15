using Application.Features.FrameMaterials.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.FrameMaterials.Rules;

public class FrameMaterialBusinessRules : BaseBusinessRules
{
    private readonly IFrameMaterialRepository _frameMaterialRepository;
    private readonly ILocalizationService _localizationService;

    public FrameMaterialBusinessRules(IFrameMaterialRepository frameMaterialRepository, ILocalizationService localizationService)
    {
        _frameMaterialRepository = frameMaterialRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, FrameMaterialsBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task FrameMaterialShouldExistWhenSelected(FrameMaterial? frameMaterial)
    {
        if (frameMaterial == null)
            await throwBusinessException(FrameMaterialsBusinessMessages.FrameMaterialNotExists);
    }

    public async Task FrameMaterialIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        FrameMaterial? frameMaterial = await _frameMaterialRepository.GetAsync(
            predicate: fm => fm.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await FrameMaterialShouldExistWhenSelected(frameMaterial);
    }
}