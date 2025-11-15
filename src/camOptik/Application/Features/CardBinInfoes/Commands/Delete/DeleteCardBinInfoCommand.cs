using Application.Features.CardBinInfoes.Constants;
using Application.Features.CardBinInfoes.Constants;
using Application.Features.CardBinInfoes.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.CardBinInfoes.Constants.CardBinInfoesOperationClaims;

namespace Application.Features.CardBinInfoes.Commands.Delete;

public class DeleteCardBinInfoCommand : IRequest<DeletedCardBinInfoResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, CardBinInfoesOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCardBinInfoes"];

    public class DeleteCardBinInfoCommandHandler : IRequestHandler<DeleteCardBinInfoCommand, DeletedCardBinInfoResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICardBinInfoRepository _cardBinInfoRepository;
        private readonly CardBinInfoBusinessRules _cardBinInfoBusinessRules;

        public DeleteCardBinInfoCommandHandler(IMapper mapper, ICardBinInfoRepository cardBinInfoRepository,
                                         CardBinInfoBusinessRules cardBinInfoBusinessRules)
        {
            _mapper = mapper;
            _cardBinInfoRepository = cardBinInfoRepository;
            _cardBinInfoBusinessRules = cardBinInfoBusinessRules;
        }

        public async Task<DeletedCardBinInfoResponse> Handle(DeleteCardBinInfoCommand request, CancellationToken cancellationToken)
        {
            CardBinInfo? cardBinInfo = await _cardBinInfoRepository.GetAsync(predicate: cbi => cbi.Id == request.Id, cancellationToken: cancellationToken);
            await _cardBinInfoBusinessRules.CardBinInfoShouldExistWhenSelected(cardBinInfo);

            await _cardBinInfoRepository.DeleteAsync(cardBinInfo!);

            DeletedCardBinInfoResponse response = _mapper.Map<DeletedCardBinInfoResponse>(cardBinInfo);
            return response;
        }
    }
}