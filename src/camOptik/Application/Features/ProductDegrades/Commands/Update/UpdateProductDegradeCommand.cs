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

namespace Application.Features.ProductDegrades.Commands.Update;

public class UpdateProductDegradeCommand : IRequest<UpdatedProductDegradeResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid ProductDetailId { get; set; }
    public required bool Degrade { get; set; }

    public string[] Roles => [Admin, Write, ProductDegradesOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetProductDegrades"];

    public class UpdateProductDegradeCommandHandler : IRequestHandler<UpdateProductDegradeCommand, UpdatedProductDegradeResponse>
    {
        private readonly IMapper _mapper;
        private readonly IProductDegradeRepository _productDegradeRepository;
        private readonly ProductDegradeBusinessRules _productDegradeBusinessRules;

        public UpdateProductDegradeCommandHandler(IMapper mapper, IProductDegradeRepository productDegradeRepository,
                                         ProductDegradeBusinessRules productDegradeBusinessRules)
        {
            _mapper = mapper;
            _productDegradeRepository = productDegradeRepository;
            _productDegradeBusinessRules = productDegradeBusinessRules;
        }

        public async Task<UpdatedProductDegradeResponse> Handle(UpdateProductDegradeCommand request, CancellationToken cancellationToken)
        {
            ProductDegrade? productDegrade = await _productDegradeRepository.GetAsync(predicate: pd => pd.Id == request.Id, cancellationToken: cancellationToken);
            await _productDegradeBusinessRules.ProductDegradeShouldExistWhenSelected(productDegrade);
            productDegrade = _mapper.Map(request, productDegrade);

            await _productDegradeRepository.UpdateAsync(productDegrade!);

            UpdatedProductDegradeResponse response = _mapper.Map<UpdatedProductDegradeResponse>(productDegrade);
            return response;
        }
    }
}