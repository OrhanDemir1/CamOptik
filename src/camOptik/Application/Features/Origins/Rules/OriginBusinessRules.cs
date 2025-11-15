using Application.Features.Origins.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.Origins.Rules;

public class OriginBusinessRules : BaseBusinessRules
{
    private readonly IOriginRepository _originRepository;
    private readonly ILocalizationService _localizationService;

    public OriginBusinessRules(IOriginRepository originRepository, ILocalizationService localizationService)
    {
        _originRepository = originRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, OriginsBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task OriginShouldExistWhenSelected(Origin? origin)
    {
        if (origin == null)
            await throwBusinessException(OriginsBusinessMessages.OriginNotExists);
    }

    public async Task OriginIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        Origin? origin = await _originRepository.GetAsync(
            predicate: o => o.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await OriginShouldExistWhenSelected(origin);
    }
}