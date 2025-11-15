using Application.Features.ProductDetailProperties.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.ProductDetailProperties.Rules;

public class ProductDetailPropertyBusinessRules : BaseBusinessRules
{
    private readonly IProductDetailPropertyRepository _productDetailPropertyRepository;
    private readonly ILocalizationService _localizationService;

    public ProductDetailPropertyBusinessRules(IProductDetailPropertyRepository productDetailPropertyRepository, ILocalizationService localizationService)
    {
        _productDetailPropertyRepository = productDetailPropertyRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, ProductDetailPropertiesBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task ProductDetailPropertyShouldExistWhenSelected(ProductDetailProperty? productDetailProperty)
    {
        if (productDetailProperty == null)
            await throwBusinessException(ProductDetailPropertiesBusinessMessages.ProductDetailPropertyNotExists);
    }

    public async Task ProductDetailPropertyIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        ProductDetailProperty? productDetailProperty = await _productDetailPropertyRepository.GetAsync(
            predicate: pdp => pdp.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await ProductDetailPropertyShouldExistWhenSelected(productDetailProperty);
    }
}