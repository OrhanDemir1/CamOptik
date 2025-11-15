using Application.Features.Neighbourhoods.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.Neighbourhoods.Rules;

public class NeighbourhoodBusinessRules : BaseBusinessRules
{
    private readonly INeighbourhoodRepository _neighbourhoodRepository;
    private readonly ILocalizationService _localizationService;

    public NeighbourhoodBusinessRules(INeighbourhoodRepository neighbourhoodRepository, ILocalizationService localizationService)
    {
        _neighbourhoodRepository = neighbourhoodRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, NeighbourhoodsBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task NeighbourhoodShouldExistWhenSelected(Neighbourhood? neighbourhood)
    {
        if (neighbourhood == null)
            await throwBusinessException(NeighbourhoodsBusinessMessages.NeighbourhoodNotExists);
    }

    public async Task NeighbourhoodIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        Neighbourhood? neighbourhood = await _neighbourhoodRepository.GetAsync(
            predicate: n => n.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await NeighbourhoodShouldExistWhenSelected(neighbourhood);
    }
}