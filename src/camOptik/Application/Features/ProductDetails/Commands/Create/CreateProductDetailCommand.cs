using Application.Features.ProductDetails.Constants;
using Application.Features.ProductDetails.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.ProductDetails.Constants.ProductDetailsOperationClaims;

namespace Application.Features.ProductDetails.Commands.Create;

public class CreateProductDetailCommand : IRequest<CreatedProductDetailResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required Guid ProductId { get; set; }
    public required Guid ModelId { get; set; }
    public required Guid ProductColorId { get; set; }
    public required Guid LensInfoId { get; set; }
    public required Guid FrameInfoId { get; set; }
    public required Guid OriginId { get; set; }

    public string[] Roles => [Admin, Write, ProductDetailsOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetProductDetails"];

    public class CreateProductDetailCommandHandler : IRequestHandler<CreateProductDetailCommand, CreatedProductDetailResponse>
    {
        private readonly IMapper _mapper;
        private readonly IProductDetailRepository _productDetailRepository;
        private readonly ProductDetailBusinessRules _productDetailBusinessRules;

        public CreateProductDetailCommandHandler(IMapper mapper, IProductDetailRepository productDetailRepository,
                                         ProductDetailBusinessRules productDetailBusinessRules)
        {
            _mapper = mapper;
            _productDetailRepository = productDetailRepository;
            _productDetailBusinessRules = productDetailBusinessRules;
        }

        public async Task<CreatedProductDetailResponse> Handle(CreateProductDetailCommand request, CancellationToken cancellationToken)
        {
            ProductDetail productDetail = _mapper.Map<ProductDetail>(request);

            await _productDetailRepository.AddAsync(productDetail);

            CreatedProductDetailResponse response = _mapper.Map<CreatedProductDetailResponse>(productDetail);
            return response;
        }
    }
}