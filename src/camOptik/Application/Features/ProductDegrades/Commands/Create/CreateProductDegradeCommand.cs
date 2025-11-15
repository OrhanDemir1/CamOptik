using Application.Features.ProductDegrades.Constants;
using Application.Features.ProductDegrades.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.ProductDegrades.Constants.ProductDegradesOperationClaims;

namespace Application.Features.ProductDegrades.Commands.Create;

public class CreateProductDegradeCommand : IRequest<CreatedProductDegradeResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required Guid ProductDetailId { get; set; }
    public required bool Degrade { get; set; }

    public string[] Roles => [Admin, Write, ProductDegradesOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetProductDegrades"];

    public class CreateProductDegradeCommandHandler : IRequestHandler<CreateProductDegradeCommand, CreatedProductDegradeResponse>
    {
        private readonly IMapper _mapper;
        private readonly IProductDegradeRepository _productDegradeRepository;
        private readonly ProductDegradeBusinessRules _productDegradeBusinessRules;

        public CreateProductDegradeCommandHandler(IMapper mapper, IProductDegradeRepository productDegradeRepository,
                                         ProductDegradeBusinessRules productDegradeBusinessRules)
        {
            _mapper = mapper;
            _productDegradeRepository = productDegradeRepository;
            _productDegradeBusinessRules = productDegradeBusinessRules;
        }

        public async Task<CreatedProductDegradeResponse> Handle(CreateProductDegradeCommand request, CancellationToken cancellationToken)
        {
            ProductDegrade productDegrade = _mapper.Map<ProductDegrade>(request);

            await _productDegradeRepository.AddAsync(productDegrade);

            CreatedProductDegradeResponse response = _mapper.Map<CreatedProductDegradeResponse>(productDegrade);
            return response;
        }
    }
}