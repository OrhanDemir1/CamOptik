using Application.Features.FrameShapes.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.FrameShapes.Rules;

public class FrameShapeBusinessRules : BaseBusinessRules
{
    private readonly IFrameShapeRepository _frameShapeRepository;
    private readonly ILocalizationService _localizationService;

    public FrameShapeBusinessRules(IFrameShapeRepository frameShapeRepository, ILocalizationService localizationService)
    {
        _frameShapeRepository = frameShapeRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, FrameShapesBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task FrameShapeShouldExistWhenSelected(FrameShape? frameShape)
    {
        if (frameShape == null)
            await throwBusinessException(FrameShapesBusinessMessages.FrameShapeNotExists);
    }

    public async Task FrameShapeIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        FrameShape? frameShape = await _frameShapeRepository.GetAsync(
            predicate: fs => fs.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await FrameShapeShouldExistWhenSelected(frameShape);
    }
}