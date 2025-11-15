using Application.Features.FrameInfoes.Constants;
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
using static Application.Features.FrameInfoes.Constants.FrameInfoesOperationClaims;

namespace Application.Features.FrameInfoes.Queries.GetList;

public class GetListFrameInfoQuery : IRequest<GetListResponse<GetListFrameInfoListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListFrameInfoes({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetFrameInfoes";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListFrameInfoQueryHandler : IRequestHandler<GetListFrameInfoQuery, GetListResponse<GetListFrameInfoListItemDto>>
    {
        private readonly IFrameInfoRepository _frameInfoRepository;
        private readonly IMapper _mapper;

        public GetListFrameInfoQueryHandler(IFrameInfoRepository frameInfoRepository, IMapper mapper)
        {
            _frameInfoRepository = frameInfoRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListFrameInfoListItemDto>> Handle(GetListFrameInfoQuery request, CancellationToken cancellationToken)
        {
            IPaginate<FrameInfo> frameInfoes = await _frameInfoRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                include: fi => fi.Include(fi => fi.FrameMaterial).ThenInclude(fm => fm.Material).Include(fi => fi.FrameColor).ThenInclude(fc => fc.Color).Include(fi => fi.FrameShape),
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListFrameInfoListItemDto> response = _mapper.Map<GetListResponse<GetListFrameInfoListItemDto>>(frameInfoes);
            return response;
        }
    }
}