using Application.Features.AgeSegments.Constants;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using MediatR;
using static Application.Features.AgeSegments.Constants.AgeSegmentsOperationClaims;

namespace Application.Features.AgeSegments.Queries.GetList;

public class GetListAgeSegmentQuery : IRequest<GetListResponse<GetListAgeSegmentListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListAgeSegments({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetAgeSegments";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListAgeSegmentQueryHandler : IRequestHandler<GetListAgeSegmentQuery, GetListResponse<GetListAgeSegmentListItemDto>>
    {
        private readonly IAgeSegmentRepository _ageSegmentRepository;
        private readonly IMapper _mapper;

        public GetListAgeSegmentQueryHandler(IAgeSegmentRepository ageSegmentRepository, IMapper mapper)
        {
            _ageSegmentRepository = ageSegmentRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListAgeSegmentListItemDto>> Handle(GetListAgeSegmentQuery request, CancellationToken cancellationToken)
        {
            IPaginate<AgeSegment> ageSegments = await _ageSegmentRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize, 
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListAgeSegmentListItemDto> response = _mapper.Map<GetListResponse<GetListAgeSegmentListItemDto>>(ageSegments);
            return response;
        }
    }
}