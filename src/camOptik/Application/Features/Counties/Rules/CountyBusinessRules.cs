using Application.Features.Counties.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.Counties.Rules;

public class CountyBusinessRules : BaseBusinessRules
{
    private readonly ICountyRepository _countyRepository;
    private readonly ILocalizationService _localizationService;

    public CountyBusinessRules(ICountyRepository countyRepository, ILocalizationService localizationService)
    {
        _countyRepository = countyRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, CountiesBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task CountyShouldExistWhenSelected(County? county)
    {
        if (county == null)
            await throwBusinessException(CountiesBusinessMessages.CountyNotExists);
    }

    public async Task CountyIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        County? county = await _countyRepository.GetAsync(
            predicate: c => c.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await CountyShouldExistWhenSelected(county);
    }
}