using Application.Features.ProductDetailProperties.Constants;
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
using static Application.Features.ProductDetailProperties.Constants.ProductDetailPropertiesOperationClaims;

namespace Application.Features.ProductDetailProperties.Commands.Delete;

public class DeleteProductDetailPropertyCommand : IRequest<DeletedProductDetailPropertyResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, ProductDetailPropertiesOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetProductDetailProperties"];

    public class DeleteProductDetailPropertyCommandHandler : IRequestHandler<DeleteProductDetailPropertyCommand, DeletedProductDetailPropertyResponse>
    {
        private readonly IMapper _mapper;
        private readonly IProductDetailPropertyRepository _productDetailPropertyRepository;
        private readonly ProductDetailPropertyBusinessRules _productDetailPropertyBusinessRules;

        public DeleteProductDetailPropertyCommandHandler(IMapper mapper, IProductDetailPropertyRepository productDetailPropertyRepository,
                                         ProductDetailPropertyBusinessRules productDetailPropertyBusinessRules)
        {
            _mapper = mapper;
            _productDetailPropertyRepository = productDetailPropertyRepository;
            _productDetailPropertyBusinessRules = productDetailPropertyBusinessRules;
        }

        public async Task<DeletedProductDetailPropertyResponse> Handle(DeleteProductDetailPropertyCommand request, CancellationToken cancellationToken)
        {
            ProductDetailProperty? productDetailProperty = await _productDetailPropertyRepository.GetAsync(predicate: pdp => pdp.Id == request.Id, cancellationToken: cancellationToken);
            await _productDetailPropertyBusinessRules.ProductDetailPropertyShouldExistWhenSelected(productDetailProperty);

            await _productDetailPropertyRepository.DeleteAsync(productDetailProperty!);

            DeletedProductDetailPropertyResponse response = _mapper.Map<DeletedProductDetailPropertyResponse>(productDetailProperty);
            return response;
        }
    }
}