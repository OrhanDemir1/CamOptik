using Application.Features.ProductDegrades.Constants;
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
using static Application.Features.ProductDegrades.Constants.ProductDegradesOperationClaims;

namespace Application.Features.ProductDegrades.Queries.GetList;

public class GetListProductDegradeQuery : IRequest<GetListResponse<GetListProductDegradeListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListProductDegrades({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetProductDegrades";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListProductDegradeQueryHandler : IRequestHandler<GetListProductDegradeQuery, GetListResponse<GetListProductDegradeListItemDto>>
    {
        private readonly IProductDegradeRepository _productDegradeRepository;
        private readonly IMapper _mapper;

        public GetListProductDegradeQueryHandler(IProductDegradeRepository productDegradeRepository, IMapper mapper)
        {
            _productDegradeRepository = productDegradeRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListProductDegradeListItemDto>> Handle(GetListProductDegradeQuery request, CancellationToken cancellationToken)
        {
            IPaginate<ProductDegrade> productDegrades = await _productDegradeRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                include: pd => pd.Include(pd => pd.ProductDetail).ThenInclude(pd => pd.Product),
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListProductDegradeListItemDto> response = _mapper.Map<GetListResponse<GetListProductDegradeListItemDto>>(productDegrades);
            return response;
        }
    }
}