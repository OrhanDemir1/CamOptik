using Application.Features.Products.Queries.GetList;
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
using static Application.Features.Products.Constants.ProductsOperationClaims;

namespace Application.Features.Products.Queries.GetListByCategoryId;
public class GetListByCategoryIdQuery : IRequest<GetListResponse<GetListProductListItemDto>>//, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }
    public Guid CategoryId { get; set; }
    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListProductsByCategoryId({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetProducts";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListProductByCategoryIdQueryHandler
        : IRequestHandler<GetListByCategoryIdQuery, GetListResponse<GetListProductListItemDto>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public GetListProductByCategoryIdQueryHandler(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListProductListItemDto>> Handle(
            GetListByCategoryIdQuery request,
            CancellationToken cancellationToken
        )
        {
            IPaginate<Product> products = await _productRepository.GetListAsync(
                predicate: x => x.CategoryId == request.CategoryId,
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                include: p => p.Include(p => p.Category).Include(p => p.Brand).Include(p => p.AgeSegment).Include(p => p.Gender).Include(p => p.Currency),
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListProductListItemDto> response = _mapper.Map<GetListResponse<GetListProductListItemDto>>(products);

            return response;
        }
    }
}
