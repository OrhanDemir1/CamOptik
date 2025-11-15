using Application.Features.Carts.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.Carts.Rules;

public class CartBusinessRules : BaseBusinessRules
{
    private readonly ICartRepository _cartRepository;
    private readonly ILocalizationService _localizationService;

    public CartBusinessRules(ICartRepository cartRepository, ILocalizationService localizationService)
    {
        _cartRepository = cartRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, CartsBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task CartShouldExistWhenSelected(Cart? cart)
    {
        if (cart == null)
            await throwBusinessException(CartsBusinessMessages.CartNotExists);
    }

    public async Task CartIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        Cart? cart = await _cartRepository.GetAsync(
            predicate: c => c.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await CartShouldExistWhenSelected(cart);
    }
}