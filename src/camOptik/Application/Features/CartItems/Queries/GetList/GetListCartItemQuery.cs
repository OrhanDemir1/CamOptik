using Application.Features.CartItems.Constants;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using static Application.Features.CartItems.Constants.CartItemsOperationClaims;

namespace Application.Features.CartItems.Queries.GetList;

public class GetListCartItemQuery : IRequest<GetListResponse<GetListCartItemListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListCartItems({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetCartItems";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListCartItemQueryHandler : IRequestHandler<GetListCartItemQuery, GetListResponse<GetListCartItemListItemDto>>
    {
        private readonly ICartItemRepository _cartItemRepository;
        private readonly IMapper _mapper;

        public GetListCartItemQueryHandler(ICartItemRepository cartItemRepository, IMapper mapper)
        {
            _cartItemRepository = cartItemRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListCartItemListItemDto>> Handle(GetListCartItemQuery request, CancellationToken cancellationToken)
        {
            IPaginate<CartItem> cartItems = await _cartItemRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                include: ci => ci.Include(ci => ci.Product),
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListCartItemListItemDto> response = _mapper.Map<GetListResponse<GetListCartItemListItemDto>>(cartItems);
            return response;
        }
    }
}