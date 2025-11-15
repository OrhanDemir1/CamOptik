using Application.Features.CartItems.Constants;
using Application.Features.CartItems.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.CartItems.Constants.CartItemsOperationClaims;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.CartItems.Queries.GetById;

public class GetByIdCartItemQuery : IRequest<GetByIdCartItemResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdCartItemQueryHandler : IRequestHandler<GetByIdCartItemQuery, GetByIdCartItemResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly CartItemBusinessRules _cartItemBusinessRules;

        public GetByIdCartItemQueryHandler(IMapper mapper, ICartItemRepository cartItemRepository, CartItemBusinessRules cartItemBusinessRules)
        {
            _mapper = mapper;
            _cartItemRepository = cartItemRepository;
            _cartItemBusinessRules = cartItemBusinessRules;
        }

        public async Task<GetByIdCartItemResponse> Handle(GetByIdCartItemQuery request, CancellationToken cancellationToken)
        {
            CartItem? cartItem = await _cartItemRepository.GetAsync(
                predicate: ci => ci.Id == request.Id,
                include: ci => ci.Include(ci => ci.Product),
                cancellationToken: cancellationToken
            );

            await _cartItemBusinessRules.CartItemShouldExistWhenSelected(cartItem);

            GetByIdCartItemResponse response = _mapper.Map<GetByIdCartItemResponse>(cartItem);
            return response;
        }
    }
}