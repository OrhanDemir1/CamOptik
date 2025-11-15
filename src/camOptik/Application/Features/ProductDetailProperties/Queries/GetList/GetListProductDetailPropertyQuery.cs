using Application.Features.ProductDetailProperties.Constants;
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
using static Application.Features.ProductDetailProperties.Constants.ProductDetailPropertiesOperationClaims;

namespace Application.Features.ProductDetailProperties.Queries.GetList;

public class GetListProductDetailPropertyQuery : IRequest<GetListResponse<GetListProductDetailPropertyListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListProductDetailProperties({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetProductDetailProperties";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListProductDetailPropertyQueryHandler : IRequestHandler<GetListProductDetailPropertyQuery, GetListResponse<GetListProductDetailPropertyListItemDto>>
    {
        private readonly IProductDetailPropertyRepository _productDetailPropertyRepository;
        private readonly IMapper _mapper;

        public GetListProductDetailPropertyQueryHandler(IProductDetailPropertyRepository productDetailPropertyRepository, IMapper mapper)
        {
            _productDetailPropertyRepository = productDetailPropertyRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListProductDetailPropertyListItemDto>> Handle(GetListProductDetailPropertyQuery request, CancellationToken cancellationToken)
        {
            IPaginate<ProductDetailProperty> productDetailProperties = await _productDetailPropertyRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                include: pdp => pdp.Include(pdp => pdp.ProductDetail).ThenInclude(pd => pd.Product),
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListProductDetailPropertyListItemDto> response = _mapper.Map<GetListResponse<GetListProductDetailPropertyListItemDto>>(productDetailProperties);
            return response;
        }
    }
}