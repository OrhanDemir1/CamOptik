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

namespace Application.Features.CardBinInfoes.Commands.Create;

public class CreateCardBinInfoCommand : IRequest<CreatedCardBinInfoResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required string BankName { get; set; }
    public required string CardFamilyName { get; set; }

    public string[] Roles => [Admin, Write, CardBinInfoesOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCardBinInfoes"];

    public class CreateCardBinInfoCommandHandler : IRequestHandler<CreateCardBinInfoCommand, CreatedCardBinInfoResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICardBinInfoRepository _cardBinInfoRepository;
        private readonly CardBinInfoBusinessRules _cardBinInfoBusinessRules;

        public CreateCardBinInfoCommandHandler(IMapper mapper, ICardBinInfoRepository cardBinInfoRepository,
                                         CardBinInfoBusinessRules cardBinInfoBusinessRules)
        {
            _mapper = mapper;
            _cardBinInfoRepository = cardBinInfoRepository;
            _cardBinInfoBusinessRules = cardBinInfoBusinessRules;
        }

        public async Task<CreatedCardBinInfoResponse> Handle(CreateCardBinInfoCommand request, CancellationToken cancellationToken)
        {
            CardBinInfo cardBinInfo = _mapper.Map<CardBinInfo>(request);

            await _cardBinInfoRepository.AddAsync(cardBinInfo);

            CreatedCardBinInfoResponse response = _mapper.Map<CreatedCardBinInfoResponse>(cardBinInfo);
            return response;
        }
    }
}