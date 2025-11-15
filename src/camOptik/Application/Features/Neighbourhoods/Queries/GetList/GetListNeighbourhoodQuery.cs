using Application.Features.Neighbourhoods.Constants;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using static Application.Features.Neighbourhoods.Constants.NeighbourhoodsOperationClaims;

namespace Application.Features.Neighbourhoods.Queries.GetList;

public class GetListNeighbourhoodQuery : IRequest<GetListResponse<GetListNeighbourhoodListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListNeighbourhoods({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetNeighbourhoods";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListNeighbourhoodQueryHandler : IRequestHandler<GetListNeighbourhoodQuery, GetListResponse<GetListNeighbourhoodListItemDto>>
    {
        private readonly INeighbourhoodRepository _neighbourhoodRepository;
        private readonly IMapper _mapper;

        public GetListNeighbourhoodQueryHandler(INeighbourhoodRepository neighbourhoodRepository, IMapper mapper)
        {
            _neighbourhoodRepository = neighbourhoodRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListNeighbourhoodListItemDto>> Handle(GetListNeighbourhoodQuery request, CancellationToken cancellationToken)
        {
            IPaginate<Neighbourhood> neighbourhoods = await _neighbourhoodRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                include: n => n.Include(n => n.County),
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListNeighbourhoodListItemDto> response = _mapper.Map<GetListResponse<GetListNeighbourhoodListItemDto>>(neighbourhoods);
            return response;
        }
    }
}