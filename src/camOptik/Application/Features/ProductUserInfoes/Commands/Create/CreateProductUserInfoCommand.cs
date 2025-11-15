using Application.Features.ProductUserInfoes.Constants;
using Application.Features.ProductUserInfoes.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.ProductUserInfoes.Constants.ProductUserInfoesOperationClaims;

namespace Application.Features.ProductUserInfoes.Commands.Create;

public class CreateProductUserInfoCommand : IRequest<CreatedProductUserInfoResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required Guid ProductId { get; set; }
    public required string Description { get; set; }
    public required string SecurityWarning { get; set; }
    public required string InstructionForUse { get; set; }

    public string[] Roles => [Admin, Write, ProductUserInfoesOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetProductUserInfoes"];

    public class CreateProductUserInfoCommandHandler : IRequestHandler<CreateProductUserInfoCommand, CreatedProductUserInfoResponse>
    {
        private readonly IMapper _mapper;
        private readonly IProductUserInfoRepository _productUserInfoRepository;
        private readonly ProductUserInfoBusinessRules _productUserInfoBusinessRules;

        public CreateProductUserInfoCommandHandler(IMapper mapper, IProductUserInfoRepository productUserInfoRepository,
                                         ProductUserInfoBusinessRules productUserInfoBusinessRules)
        {
            _mapper = mapper;
            _productUserInfoRepository = productUserInfoRepository;
            _productUserInfoBusinessRules = productUserInfoBusinessRules;
        }

        public async Task<CreatedProductUserInfoResponse> Handle(CreateProductUserInfoCommand request, CancellationToken cancellationToken)
        {
            ProductUserInfo productUserInfo = _mapper.Map<ProductUserInfo>(request);

            await _productUserInfoRepository.AddAsync(productUserInfo);

            CreatedProductUserInfoResponse response = _mapper.Map<CreatedProductUserInfoResponse>(productUserInfo);
            return response;
        }
    }
}