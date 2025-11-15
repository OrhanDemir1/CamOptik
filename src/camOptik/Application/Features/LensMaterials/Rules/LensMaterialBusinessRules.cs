using Application.Features.LensMaterials.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.LensMaterials.Rules;

public class LensMaterialBusinessRules : BaseBusinessRules
{
    private readonly ILensMaterialRepository _lensMaterialRepository;
    private readonly ILocalizationService _localizationService;

    public LensMaterialBusinessRules(ILensMaterialRepository lensMaterialRepository, ILocalizationService localizationService)
    {
        _lensMaterialRepository = lensMaterialRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, LensMaterialsBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task LensMaterialShouldExistWhenSelected(LensMaterial? lensMaterial)
    {
        if (lensMaterial == null)
            await throwBusinessException(LensMaterialsBusinessMessages.LensMaterialNotExists);
    }

    public async Task LensMaterialIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        LensMaterial? lensMaterial = await _lensMaterialRepository.GetAsync(
            predicate: lm => lm.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await LensMaterialShouldExistWhenSelected(lensMaterial);
    }
}