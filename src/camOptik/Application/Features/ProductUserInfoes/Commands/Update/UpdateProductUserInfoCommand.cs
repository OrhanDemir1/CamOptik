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

namespace Application.Features.ProductUserInfoes.Commands.Update;

public class UpdateProductUserInfoCommand : IRequest<UpdatedProductUserInfoResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid ProductId { get; set; }
    public required string Description { get; set; }
    public required string SecurityWarning { get; set; }
    public required string InstructionForUse { get; set; }

    public string[] Roles => [Admin, Write, ProductUserInfoesOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetProductUserInfoes"];

    public class UpdateProductUserInfoCommandHandler : IRequestHandler<UpdateProductUserInfoCommand, UpdatedProductUserInfoResponse>
    {
        private readonly IMapper _mapper;
        private readonly IProductUserInfoRepository _productUserInfoRepository;
        private readonly ProductUserInfoBusinessRules _productUserInfoBusinessRules;

        public UpdateProductUserInfoCommandHandler(IMapper mapper, IProductUserInfoRepository productUserInfoRepository,
                                         ProductUserInfoBusinessRules productUserInfoBusinessRules)
        {
            _mapper = mapper;
            _productUserInfoRepository = productUserInfoRepository;
            _productUserInfoBusinessRules = productUserInfoBusinessRules;
        }

        public async Task<UpdatedProductUserInfoResponse> Handle(UpdateProductUserInfoCommand request, CancellationToken cancellationToken)
        {
            ProductUserInfo? productUserInfo = await _productUserInfoRepository.GetAsync(predicate: pui => pui.Id == request.Id, cancellationToken: cancellationToken);
            await _productUserInfoBusinessRules.ProductUserInfoShouldExistWhenSelected(productUserInfo);
            productUserInfo = _mapper.Map(request, productUserInfo);

            await _productUserInfoRepository.UpdateAsync(productUserInfo!);

            UpdatedProductUserInfoResponse response = _mapper.Map<UpdatedProductUserInfoResponse>(productUserInfo);
            return response;
        }
    }
}