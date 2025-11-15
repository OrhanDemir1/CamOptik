using Application.Features.LensInfoes.Constants;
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
using static Application.Features.LensInfoes.Constants.LensInfoesOperationClaims;

namespace Application.Features.LensInfoes.Queries.GetList;

public class GetListLensInfoQuery : IRequest<GetListResponse<GetListLensInfoListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListLensInfoes({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetLensInfoes";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListLensInfoQueryHandler : IRequestHandler<GetListLensInfoQuery, GetListResponse<GetListLensInfoListItemDto>>
    {
        private readonly ILensInfoRepository _lensInfoRepository;
        private readonly IMapper _mapper;

        public GetListLensInfoQueryHandler(ILensInfoRepository lensInfoRepository, IMapper mapper)
        {
            _lensInfoRepository = lensInfoRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListLensInfoListItemDto>> Handle(GetListLensInfoQuery request, CancellationToken cancellationToken)
        {
            IPaginate<LensInfo> lensInfoes = await _lensInfoRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                include: li => li.Include(li => li.LensColor).ThenInclude(lc => lc.Color).Include(li => li.LensMaterial).ThenInclude(lm => lm.Material),
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListLensInfoListItemDto> response = _mapper.Map<GetListResponse<GetListLensInfoListItemDto>>(lensInfoes);
            return response;
        }
    }
}