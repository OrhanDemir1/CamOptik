using Application.Features.Origins.Constants;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using MediatR;
using static Application.Features.Origins.Constants.OriginsOperationClaims;

namespace Application.Features.Origins.Queries.GetList;

public class GetListOriginQuery : IRequest<GetListResponse<GetListOriginListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListOrigins({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetOrigins";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListOriginQueryHandler : IRequestHandler<GetListOriginQuery, GetListResponse<GetListOriginListItemDto>>
    {
        private readonly IOriginRepository _originRepository;
        private readonly IMapper _mapper;

        public GetListOriginQueryHandler(IOriginRepository originRepository, IMapper mapper)
        {
            _originRepository = originRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListOriginListItemDto>> Handle(GetListOriginQuery request, CancellationToken cancellationToken)
        {
            IPaginate<Origin> origins = await _originRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize, 
                cancellationToken: cancellationToken
            );


            GetListResponse<GetListOriginListItemDto> response = _mapper.Map<GetListResponse<GetListOriginListItemDto>>(origins);
            return response;
        }
    }
}