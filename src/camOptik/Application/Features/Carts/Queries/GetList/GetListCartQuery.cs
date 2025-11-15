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
using static Application.Features.Carts.Constants.CartsOperationClaims;

namespace Application.Features.Carts.Queries.GetList;

public class GetListCartQuery : IRequest<GetListResponse<GetListCartListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListCarts({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetCarts";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListCartQueryHandler : IRequestHandler<GetListCartQuery, GetListResponse<GetListCartListItemDto>>
    {
        private readonly ICartRepository _cartRepository;
        private readonly IMapper _mapper;

        public GetListCartQueryHandler(ICartRepository cartRepository, IMapper mapper)
        {
            _cartRepository = cartRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListCartListItemDto>> Handle(GetListCartQuery request, CancellationToken cancellationToken)
        {
            IPaginate<Cart> carts = await _cartRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                include: c => c.Include(c => c.Customer),
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListCartListItemDto> response = _mapper.Map<GetListResponse<GetListCartListItemDto>>(carts);
            return response;
        }
    }
}