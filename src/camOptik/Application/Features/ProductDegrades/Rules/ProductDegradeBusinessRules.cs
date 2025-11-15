using Application.Features.ProductDegrades.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.ProductDegrades.Rules;

public class ProductDegradeBusinessRules : BaseBusinessRules
{
    private readonly IProductDegradeRepository _productDegradeRepository;
    private readonly ILocalizationService _localizationService;

    public ProductDegradeBusinessRules(IProductDegradeRepository productDegradeRepository, ILocalizationService localizationService)
    {
        _productDegradeRepository = productDegradeRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, ProductDegradesBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task ProductDegradeShouldExistWhenSelected(ProductDegrade? productDegrade)
    {
        if (productDegrade == null)
            await throwBusinessException(ProductDegradesBusinessMessages.ProductDegradeNotExists);
    }

    public async Task ProductDegradeIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        ProductDegrade? productDegrade = await _productDegradeRepository.GetAsync(
            predicate: pd => pd.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await ProductDegradeShouldExistWhenSelected(productDegrade);
    }
}