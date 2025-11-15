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

namespace Application.Features.CartItems.Commands.Create;

public class CreateCartItemCommand : IRequest<CreatedCartItemResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required Guid CartId { get; set; }
    public required Guid ProductId { get; set; }
    public required int Quantity { get; set; }

    public string[] Roles => [Admin, Write, CartItemsOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCartItems"];

    public class CreateCartItemCommandHandler : IRequestHandler<CreateCartItemCommand, CreatedCartItemResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly CartItemBusinessRules _cartItemBusinessRules;

        public CreateCartItemCommandHandler(IMapper mapper, ICartItemRepository cartItemRepository,
                                         CartItemBusinessRules cartItemBusinessRules)
        {
            _mapper = mapper;
            _cartItemRepository = cartItemRepository;
            _cartItemBusinessRules = cartItemBusinessRules;
        }

        public async Task<CreatedCartItemResponse> Handle(CreateCartItemCommand request, CancellationToken cancellationToken)
        {
            CartItem cartItem = _mapper.Map<CartItem>(request);

            await _cartItemRepository.AddAsync(cartItem);

            CreatedCartItemResponse response = _mapper.Map<CreatedCartItemResponse>(cartItem);
            return response;
        }
    }
}