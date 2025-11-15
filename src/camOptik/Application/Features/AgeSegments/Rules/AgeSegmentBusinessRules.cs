using Application.Features.AgeSegments.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.AgeSegments.Rules;

public class AgeSegmentBusinessRules : BaseBusinessRules
{
    private readonly IAgeSegmentRepository _ageSegmentRepository;
    private readonly ILocalizationService _localizationService;

    public AgeSegmentBusinessRules(IAgeSegmentRepository ageSegmentRepository, ILocalizationService localizationService)
    {
        _ageSegmentRepository = ageSegmentRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, AgeSegmentsBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task AgeSegmentShouldExistWhenSelected(AgeSegment? ageSegment)
    {
        if (ageSegment == null)
            await throwBusinessException(AgeSegmentsBusinessMessages.AgeSegmentNotExists);
    }

    public async Task AgeSegmentIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        AgeSegment? ageSegment = await _ageSegmentRepository.GetAsync(
            predicate: ages => ages.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await AgeSegmentShouldExistWhenSelected(ageSegment);
    }
}