using Application.Features.CartItems.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.CartItems.Rules;

public class CartItemBusinessRules : BaseBusinessRules
{
    private readonly ICartItemRepository _cartItemRepository;
    private readonly ILocalizationService _localizationService;

    public CartItemBusinessRules(ICartItemRepository cartItemRepository, ILocalizationService localizationService)
    {
        _cartItemRepository = cartItemRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, CartItemsBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task CartItemShouldExistWhenSelected(CartItem? cartItem)
    {
        if (cartItem == null)
            await throwBusinessException(CartItemsBusinessMessages.CartItemNotExists);
    }

    public async Task CartItemIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        CartItem? cartItem = await _cartItemRepository.GetAsync(
            predicate: ci => ci.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await CartItemShouldExistWhenSelected(cartItem);
    }
}