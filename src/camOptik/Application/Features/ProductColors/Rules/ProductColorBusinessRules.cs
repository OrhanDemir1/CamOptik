using Application.Features.ProductColors.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.ProductColors.Rules;

public class ProductColorBusinessRules : BaseBusinessRules
{
    private readonly IProductColorRepository _productColorRepository;
    private readonly ILocalizationService _localizationService;

    public ProductColorBusinessRules(IProductColorRepository productColorRepository, ILocalizationService localizationService)
    {
        _productColorRepository = productColorRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, ProductColorsBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task ProductColorShouldExistWhenSelected(ProductColor? productColor)
    {
        if (productColor == null)
            await throwBusinessException(ProductColorsBusinessMessages.ProductColorNotExists);
    }

    public async Task ProductColorIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        ProductColor? productColor = await _productColorRepository.GetAsync(
            predicate: pc => pc.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await ProductColorShouldExistWhenSelected(productColor);
    }
}