using Application.Features.CartItems.Constants;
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

namespace Application.Features.CartItems.Commands.Delete;

public class DeleteCartItemCommand : IRequest<DeletedCartItemResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, CartItemsOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCartItems"];

    public class DeleteCartItemCommandHandler : IRequestHandler<DeleteCartItemCommand, DeletedCartItemResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly CartItemBusinessRules _cartItemBusinessRules;

        public DeleteCartItemCommandHandler(IMapper mapper, ICartItemRepository cartItemRepository,
                                         CartItemBusinessRules cartItemBusinessRules)
        {
            _mapper = mapper;
            _cartItemRepository = cartItemRepository;
            _cartItemBusinessRules = cartItemBusinessRules;
        }

        public async Task<DeletedCartItemResponse> Handle(DeleteCartItemCommand request, CancellationToken cancellationToken)
        {
            CartItem? cartItem = await _cartItemRepository.GetAsync(predicate: ci => ci.Id == request.Id, cancellationToken: cancellationToken);
            await _cartItemBusinessRules.CartItemShouldExistWhenSelected(cartItem);

            await _cartItemRepository.DeleteAsync(cartItem!);

            DeletedCartItemResponse response = _mapper.Map<DeletedCartItemResponse>(cartItem);
            return response;
        }
    }
}