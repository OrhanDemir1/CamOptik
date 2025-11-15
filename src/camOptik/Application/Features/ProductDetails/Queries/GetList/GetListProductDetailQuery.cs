using Application.Features.ProductDetails.Constants;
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
using static Application.Features.ProductDetails.Constants.ProductDetailsOperationClaims;

namespace Application.Features.ProductDetails.Queries.GetList;

public class GetListProductDetailQuery : IRequest<GetListResponse<GetListProductDetailListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListProductDetails({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetProductDetails";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListProductDetailQueryHandler : IRequestHandler<GetListProductDetailQuery, GetListResponse<GetListProductDetailListItemDto>>
    {
        private readonly IProductDetailRepository _productDetailRepository;
        private readonly IMapper _mapper;

        public GetListProductDetailQueryHandler(IProductDetailRepository productDetailRepository, IMapper mapper)
        {
            _productDetailRepository = productDetailRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListProductDetailListItemDto>> Handle(GetListProductDetailQuery request, CancellationToken cancellationToken)
        {
            IPaginate<ProductDetail> productDetails = await _productDetailRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                include: pd => pd.Include(pd => pd.Product).Include(pd => pd.Model)
                .Include(pd => pd.ProductColor).ThenInclude(pc => pc.Color)
                .Include(pd => pd.LensInfo).ThenInclude(li => li.LensMaterial).ThenInclude(lm => lm.Material)
                .Include(pd => pd.LensInfo).ThenInclude(li => li.LensColor).ThenInclude(lm => lm.Color)
                .Include(pd => pd.FrameInfo).ThenInclude(li => li.FrameColor).ThenInclude(lm => lm.Color)
                .Include(pd => pd.FrameInfo).ThenInclude(li => li.FrameMaterial).ThenInclude(lm => lm.Material)
                .Include(pd => pd.FrameInfo).ThenInclude(li => li.FrameShape)
                .Include(pd => pd.Origin),
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListProductDetailListItemDto> response = _mapper.Map<GetListResponse<GetListProductDetailListItemDto>>(productDetails);
            return response;
        }
    }
}