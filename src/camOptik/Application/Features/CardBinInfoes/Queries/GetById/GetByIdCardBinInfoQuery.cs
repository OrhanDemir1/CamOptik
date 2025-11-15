using Application.Features.CardBinInfoes.Constants;
using Application.Features.CardBinInfoes.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.CardBinInfoes.Constants.CardBinInfoesOperationClaims;

namespace Application.Features.CardBinInfoes.Queries.GetById;

public class GetByIdCardBinInfoQuery : IRequest<GetByIdCardBinInfoResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdCardBinInfoQueryHandler : IRequestHandler<GetByIdCardBinInfoQuery, GetByIdCardBinInfoResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICardBinInfoRepository _cardBinInfoRepository;
        private readonly CardBinInfoBusinessRules _cardBinInfoBusinessRules;

        public GetByIdCardBinInfoQueryHandler(IMapper mapper, ICardBinInfoRepository cardBinInfoRepository, CardBinInfoBusinessRules cardBinInfoBusinessRules)
        {
            _mapper = mapper;
            _cardBinInfoRepository = cardBinInfoRepository;
            _cardBinInfoBusinessRules = cardBinInfoBusinessRules;
        }

        public async Task<GetByIdCardBinInfoResponse> Handle(GetByIdCardBinInfoQuery request, CancellationToken cancellationToken)
        {
            CardBinInfo? cardBinInfo = await _cardBinInfoRepository.GetAsync(predicate: cbi => cbi.Id == request.Id, cancellationToken: cancellationToken);
            await _cardBinInfoBusinessRules.CardBinInfoShouldExistWhenSelected(cardBinInfo);

            GetByIdCardBinInfoResponse response = _mapper.Map<GetByIdCardBinInfoResponse>(cardBinInfo);
            return response;
        }
    }
}