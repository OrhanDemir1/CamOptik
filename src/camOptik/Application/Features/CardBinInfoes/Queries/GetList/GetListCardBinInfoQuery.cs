using Application.Features.CardBinInfoes.Constants;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using MediatR;
using static Application.Features.CardBinInfoes.Constants.CardBinInfoesOperationClaims;

namespace Application.Features.CardBinInfoes.Queries.GetList;

public class GetListCardBinInfoQuery : IRequest<GetListResponse<GetListCardBinInfoListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListCardBinInfoes({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetCardBinInfoes";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListCardBinInfoQueryHandler : IRequestHandler<GetListCardBinInfoQuery, GetListResponse<GetListCardBinInfoListItemDto>>
    {
        private readonly ICardBinInfoRepository _cardBinInfoRepository;
        private readonly IMapper _mapper;

        public GetListCardBinInfoQueryHandler(ICardBinInfoRepository cardBinInfoRepository, IMapper mapper)
        {
            _cardBinInfoRepository = cardBinInfoRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListCardBinInfoListItemDto>> Handle(GetListCardBinInfoQuery request, CancellationToken cancellationToken)
        {
            IPaginate<CardBinInfo> cardBinInfoes = await _cardBinInfoRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize, 
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListCardBinInfoListItemDto> response = _mapper.Map<GetListResponse<GetListCardBinInfoListItemDto>>(cardBinInfoes);
            return response;
        }
    }
}