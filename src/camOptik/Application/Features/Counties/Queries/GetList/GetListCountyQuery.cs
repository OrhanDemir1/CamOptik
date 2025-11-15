using Application.Features.Counties.Constants;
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
using static Application.Features.Counties.Constants.CountiesOperationClaims;

namespace Application.Features.Counties.Queries.GetList;

public class GetListCountyQuery : IRequest<GetListResponse<GetListCountyListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListCounties({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetCounties";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListCountyQueryHandler : IRequestHandler<GetListCountyQuery, GetListResponse<GetListCountyListItemDto>>
    {
        private readonly ICountyRepository _countyRepository;
        private readonly IMapper _mapper;

        public GetListCountyQueryHandler(ICountyRepository countyRepository, IMapper mapper)
        {
            _countyRepository = countyRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListCountyListItemDto>> Handle(GetListCountyQuery request, CancellationToken cancellationToken)
        {
            IPaginate<County> counties = await _countyRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                include: c => c.Include(c => c.City),
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListCountyListItemDto> response = _mapper.Map<GetListResponse<GetListCountyListItemDto>>(counties);
            return response;
        }
    }
}