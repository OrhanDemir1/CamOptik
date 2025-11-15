using Application.Features.ProductColors.Constants;
using Application.Features.ProductColors.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.ProductColors.Constants.ProductColorsOperationClaims;

namespace Application.Features.ProductColors.Commands.Create;

public class CreateProductColorCommand : IRequest<CreatedProductColorResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required Guid ColorId { get; set; }

    public string[] Roles => [Admin, Write, ProductColorsOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetProductColors"];

    public class CreateProductColorCommandHandler : IRequestHandler<CreateProductColorCommand, CreatedProductColorResponse>
    {
        private readonly IMapper _mapper;
        private readonly IProductColorRepository _productColorRepository;
        private readonly ProductColorBusinessRules _productColorBusinessRules;

        public CreateProductColorCommandHandler(IMapper mapper, IProductColorRepository productColorRepository,
                                         ProductColorBusinessRules productColorBusinessRules)
        {
            _mapper = mapper;
            _productColorRepository = productColorRepository;
            _productColorBusinessRules = productColorBusinessRules;
        }

        public async Task<CreatedProductColorResponse> Handle(CreateProductColorCommand request, CancellationToken cancellationToken)
        {
            ProductColor productColor = _mapper.Map<ProductColor>(request);

            await _productColorRepository.AddAsync(productColor);

            CreatedProductColorResponse response = _mapper.Map<CreatedProductColorResponse>(productColor);
            return response;
        }
    }
}