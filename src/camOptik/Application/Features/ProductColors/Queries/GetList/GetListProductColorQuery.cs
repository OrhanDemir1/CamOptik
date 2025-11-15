using Application.Features.ProductColors.Constants;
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
using static Application.Features.ProductColors.Constants.ProductColorsOperationClaims;

namespace Application.Features.ProductColors.Queries.GetList;

public class GetListProductColorQuery : IRequest<GetListResponse<GetListProductColorListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListProductColors({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetProductColors";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListProductColorQueryHandler : IRequestHandler<GetListProductColorQuery, GetListResponse<GetListProductColorListItemDto>>
    {
        private readonly IProductColorRepository _productColorRepository;
        private readonly IMapper _mapper;

        public GetListProductColorQueryHandler(IProductColorRepository productColorRepository, IMapper mapper)
        {
            _productColorRepository = productColorRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListProductColorListItemDto>> Handle(GetListProductColorQuery request, CancellationToken cancellationToken)
        {
            IPaginate<ProductColor> productColors = await _productColorRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                include: pc => pc.Include(pc => pc.Color),
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListProductColorListItemDto> response = _mapper.Map<GetListResponse<GetListProductColorListItemDto>>(productColors);
            return response;
        }
    }
}