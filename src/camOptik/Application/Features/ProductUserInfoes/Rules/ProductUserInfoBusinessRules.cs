using Application.Features.ProductUserInfoes.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.ProductUserInfoes.Rules;

public class ProductUserInfoBusinessRules : BaseBusinessRules
{
    private readonly IProductUserInfoRepository _productUserInfoRepository;
    private readonly ILocalizationService _localizationService;

    public ProductUserInfoBusinessRules(IProductUserInfoRepository productUserInfoRepository, ILocalizationService localizationService)
    {
        _productUserInfoRepository = productUserInfoRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, ProductUserInfoesBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task ProductUserInfoShouldExistWhenSelected(ProductUserInfo? productUserInfo)
    {
        if (productUserInfo == null)
            await throwBusinessException(ProductUserInfoesBusinessMessages.ProductUserInfoNotExists);
    }

    public async Task ProductUserInfoIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        ProductUserInfo? productUserInfo = await _productUserInfoRepository.GetAsync(
            predicate: pui => pui.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await ProductUserInfoShouldExistWhenSelected(productUserInfo);
    }
}