using Application.Features.ProductDetails.Constants;
using Application.Features.ProductDetails.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.ProductDetails.Constants.ProductDetailsOperationClaims;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.ProductDetails.Queries.GetById;

public class GetByIdProductDetailQuery : IRequest<GetByIdProductDetailResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdProductDetailQueryHandler : IRequestHandler<GetByIdProductDetailQuery, GetByIdProductDetailResponse>
    {
        private readonly IMapper _mapper;
        private readonly IProductDetailRepository _productDetailRepository;
        private readonly ProductDetailBusinessRules _productDetailBusinessRules;

        public GetByIdProductDetailQueryHandler(IMapper mapper, IProductDetailRepository productDetailRepository, ProductDetailBusinessRules productDetailBusinessRules)
        {
            _mapper = mapper;
            _productDetailRepository = productDetailRepository;
            _productDetailBusinessRules = productDetailBusinessRules;
        }

        public async Task<GetByIdProductDetailResponse> Handle(GetByIdProductDetailQuery request, CancellationToken cancellationToken)
        {
            ProductDetail? productDetail = await _productDetailRepository.GetAsync(
                predicate: pd => pd.Id == request.Id,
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
            await _productDetailBusinessRules.ProductDetailShouldExistWhenSelected(productDetail);

            GetByIdProductDetailResponse response = _mapper.Map<GetByIdProductDetailResponse>(productDetail);
            return response;
        }
    }
}