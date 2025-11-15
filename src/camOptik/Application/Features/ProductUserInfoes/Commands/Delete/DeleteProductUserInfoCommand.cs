using Application.Features.ProductUserInfoes.Constants;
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

namespace Application.Features.ProductUserInfoes.Commands.Delete;

public class DeleteProductUserInfoCommand : IRequest<DeletedProductUserInfoResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, ProductUserInfoesOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetProductUserInfoes"];

    public class DeleteProductUserInfoCommandHandler : IRequestHandler<DeleteProductUserInfoCommand, DeletedProductUserInfoResponse>
    {
        private readonly IMapper _mapper;
        private readonly IProductUserInfoRepository _productUserInfoRepository;
        private readonly ProductUserInfoBusinessRules _productUserInfoBusinessRules;

        public DeleteProductUserInfoCommandHandler(IMapper mapper, IProductUserInfoRepository productUserInfoRepository,
                                         ProductUserInfoBusinessRules productUserInfoBusinessRules)
        {
            _mapper = mapper;
            _productUserInfoRepository = productUserInfoRepository;
            _productUserInfoBusinessRules = productUserInfoBusinessRules;
        }

        public async Task<DeletedProductUserInfoResponse> Handle(DeleteProductUserInfoCommand request, CancellationToken cancellationToken)
        {
            ProductUserInfo? productUserInfo = await _productUserInfoRepository.GetAsync(predicate: pui => pui.Id == request.Id, cancellationToken: cancellationToken);
            await _productUserInfoBusinessRules.ProductUserInfoShouldExistWhenSelected(productUserInfo);

            await _productUserInfoRepository.DeleteAsync(productUserInfo!);

            DeletedProductUserInfoResponse response = _mapper.Map<DeletedProductUserInfoResponse>(productUserInfo);
            return response;
        }
    }
}