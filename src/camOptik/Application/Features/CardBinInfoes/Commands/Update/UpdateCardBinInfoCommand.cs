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

namespace Application.Features.CardBinInfoes.Commands.Update;

public class UpdateCardBinInfoCommand : IRequest<UpdatedCardBinInfoResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required string BankName { get; set; }
    public required string CardFamilyName { get; set; }

    public string[] Roles => [Admin, Write, CardBinInfoesOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCardBinInfoes"];

    public class UpdateCardBinInfoCommandHandler : IRequestHandler<UpdateCardBinInfoCommand, UpdatedCardBinInfoResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICardBinInfoRepository _cardBinInfoRepository;
        private readonly CardBinInfoBusinessRules _cardBinInfoBusinessRules;

        public UpdateCardBinInfoCommandHandler(IMapper mapper, ICardBinInfoRepository cardBinInfoRepository,
                                         CardBinInfoBusinessRules cardBinInfoBusinessRules)
        {
            _mapper = mapper;
            _cardBinInfoRepository = cardBinInfoRepository;
            _cardBinInfoBusinessRules = cardBinInfoBusinessRules;
        }

        public async Task<UpdatedCardBinInfoResponse> Handle(UpdateCardBinInfoCommand request, CancellationToken cancellationToken)
        {
            CardBinInfo? cardBinInfo = await _cardBinInfoRepository.GetAsync(predicate: cbi => cbi.Id == request.Id, cancellationToken: cancellationToken);
            await _cardBinInfoBusinessRules.CardBinInfoShouldExistWhenSelected(cardBinInfo);
            cardBinInfo = _mapper.Map(request, cardBinInfo);

            await _cardBinInfoRepository.UpdateAsync(cardBinInfo!);

            UpdatedCardBinInfoResponse response = _mapper.Map<UpdatedCardBinInfoResponse>(cardBinInfo);
            return response;
        }
    }
}