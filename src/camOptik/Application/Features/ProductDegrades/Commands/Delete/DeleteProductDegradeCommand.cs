using Application.Features.ProductDegrades.Constants;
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

namespace Application.Features.ProductDegrades.Commands.Delete;

public class DeleteProductDegradeCommand : IRequest<DeletedProductDegradeResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, ProductDegradesOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetProductDegrades"];

    public class DeleteProductDegradeCommandHandler : IRequestHandler<DeleteProductDegradeCommand, DeletedProductDegradeResponse>
    {
        private readonly IMapper _mapper;
        private readonly IProductDegradeRepository _productDegradeRepository;
        private readonly ProductDegradeBusinessRules _productDegradeBusinessRules;

        public DeleteProductDegradeCommandHandler(IMapper mapper, IProductDegradeRepository productDegradeRepository,
                                         ProductDegradeBusinessRules productDegradeBusinessRules)
        {
            _mapper = mapper;
            _productDegradeRepository = productDegradeRepository;
            _productDegradeBusinessRules = productDegradeBusinessRules;
        }

        public async Task<DeletedProductDegradeResponse> Handle(DeleteProductDegradeCommand request, CancellationToken cancellationToken)
        {
            ProductDegrade? productDegrade = await _productDegradeRepository.GetAsync(predicate: pd => pd.Id == request.Id, cancellationToken: cancellationToken);
            await _productDegradeBusinessRules.ProductDegradeShouldExistWhenSelected(productDegrade);

            await _productDegradeRepository.DeleteAsync(productDegrade!);

            DeletedProductDegradeResponse response = _mapper.Map<DeletedProductDegradeResponse>(productDegrade);
            return response;
        }
    }
}