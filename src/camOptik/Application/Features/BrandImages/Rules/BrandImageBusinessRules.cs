using Application.Features.BrandImages.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.BrandImages.Rules;

public class BrandImageBusinessRules : BaseBusinessRules
{
    private readonly IBrandImageRepository _brandImageRepository;
    private readonly ILocalizationService _localizationService;

    public BrandImageBusinessRules(IBrandImageRepository brandImageRepository, ILocalizationService localizationService)
    {
        _brandImageRepository = brandImageRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, BrandImagesBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task BrandImageShouldExistWhenSelected(BrandImage? brandImage)
    {
        if (brandImage == null)
            await throwBusinessException(BrandImagesBusinessMessages.BrandImageNotExists);
    }

    public async Task BrandImageIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        BrandImage? brandImage = await _brandImageRepository.GetAsync(
            predicate: bi => bi.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await BrandImageShouldExistWhenSelected(brandImage);
    }
}