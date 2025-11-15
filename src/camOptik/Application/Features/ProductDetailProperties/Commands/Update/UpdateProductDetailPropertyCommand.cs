using Application.Features.ProductDetailProperties.Constants;
using Application.Features.ProductDetailProperties.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using Domain.Enums;
using static Application.Features.ProductDetailProperties.Constants.ProductDetailPropertiesOperationClaims;

namespace Application.Features.ProductDetailProperties.Commands.Update;

public class UpdateProductDetailPropertyCommand : IRequest<UpdatedProductDetailPropertyResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid ProductDetailId { get; set; }
    public required string ProductCode { get; set; }
    public required short BridgeWidth { get; set; }
    public required short TempleLength { get; set; }
    public required Measurement Measurement { get; set; }
    public required double Star { get; set; }
    public required bool Mirror { get; set; }
    public required bool Polarize { get; set; }
    public required bool UvProtection { get; set; }

    public string[] Roles => [Admin, Write, ProductDetailPropertiesOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetProductDetailProperties"];

    public class UpdateProductDetailPropertyCommandHandler : IRequestHandler<UpdateProductDetailPropertyCommand, UpdatedProductDetailPropertyResponse>
    {
        private readonly IMapper _mapper;
        private readonly IProductDetailPropertyRepository _productDetailPropertyRepository;
        private readonly ProductDetailPropertyBusinessRules _productDetailPropertyBusinessRules;

        public UpdateProductDetailPropertyCommandHandler(IMapper mapper, IProductDetailPropertyRepository productDetailPropertyRepository,
                                         ProductDetailPropertyBusinessRules productDetailPropertyBusinessRules)
        {
            _mapper = mapper;
            _productDetailPropertyRepository = productDetailPropertyRepository;
            _productDetailPropertyBusinessRules = productDetailPropertyBusinessRules;
        }

        public async Task<UpdatedProductDetailPropertyResponse> Handle(UpdateProductDetailPropertyCommand request, CancellationToken cancellationToken)
        {
            ProductDetailProperty? productDetailProperty = await _productDetailPropertyRepository.GetAsync(predicate: pdp => pdp.Id == request.Id, cancellationToken: cancellationToken);
            await _productDetailPropertyBusinessRules.ProductDetailPropertyShouldExistWhenSelected(productDetailProperty);
            productDetailProperty = _mapper.Map(request, productDetailProperty);

            await _productDetailPropertyRepository.UpdateAsync(productDetailProperty!);

            UpdatedProductDetailPropertyResponse response = _mapper.Map<UpdatedProductDetailPropertyResponse>(productDetailProperty);
            return response;
        }
    }
}