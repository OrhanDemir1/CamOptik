using Application.Features.CartItems.Constants;
using Application.Features.CartItems.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.CartItems.Constants.CartItemsOperationClaims;

namespace Application.Features.CartItems.Commands.Update;

public class UpdateCartItemCommand : IRequest<UpdatedCartItemResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid CartId { get; set; }
    public required Guid ProductId { get; set; }
    public required int Quantity { get; set; }

    public string[] Roles => [Admin, Write, CartItemsOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCartItems"];

    public class UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand, UpdatedCartItemResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly CartItemBusinessRules _cartItemBusinessRules;

        public UpdateCartItemCommandHandler(IMapper mapper, ICartItemRepository cartItemRepository,
                                         CartItemBusinessRules cartItemBusinessRules)
        {
            _mapper = mapper;
            _cartItemRepository = cartItemRepository;
            _cartItemBusinessRules = cartItemBusinessRules;
        }

        public async Task<UpdatedCartItemResponse> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
        {
            CartItem? cartItem = await _cartItemRepository.GetAsync(predicate: ci => ci.Id == request.Id, cancellationToken: cancellationToken);
            await _cartItemBusinessRules.CartItemShouldExistWhenSelected(cartItem);
            cartItem = _mapper.Map(request, cartItem);

            await _cartItemRepository.UpdateAsync(cartItem!);

            UpdatedCartItemResponse response = _mapper.Map<UpdatedCartItemResponse>(cartItem);
            return response;
        }
    }
}